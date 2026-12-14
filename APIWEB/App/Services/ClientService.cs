using SistemaFacturacion.App.DTOs;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using SistemaFacturacion.Domain.Common;
using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<IReadOnlyList<ClientResponse>> GetAllAsync(string? search, bool? isActive)
    {
        var clients = await _clientRepository.GetAllAsync(search?.Trim(), isActive);

        return clients.Select(ClientResponse.FromEntity).ToList();
    }

    public async Task<ClientResponse> GetByIdAsync(int id)
    {
        var client = await GetClientOrThrowAsync(id);

        return ClientResponse.FromEntity(client);
    }

    public async Task<ClientResponse> GetByCodeAsync(string code)
    {
        var client = await _clientRepository.GetByCodeAsync(code.Trim())
            ?? throw new NotFoundException($"No existe un cliente con código '{code}'.");

        return ClientResponse.FromEntity(client);
    }

    public async Task<ClientResponse> CreateAsync(CreateClientRequest request)
    {
        await EnsureTaxIdIsFreeAsync(request.TaxId);

        var client = new Client(
            await _clientRepository.GetNextCodeAsync(),
            request.Name,
            request.TaxId,
            request.TaxpayerType,
            request.Address,
            request.City,
            request.PhoneNumber,
            request.Email,
            request.CreditLimit);

        await _clientRepository.AddAsync(client);
        await _clientRepository.SaveChangesAsync();

        return ClientResponse.FromEntity(client);
    }

    public async Task<ClientResponse> UpdateAsync(int id, UpdateClientRequest request)
    {
        var client = await GetClientOrThrowAsync(id);

        await EnsureTaxIdIsFreeAsync(request.TaxId, excludeId: id);

        client.Update(
            request.Name,
            request.TaxId,
            request.TaxpayerType,
            request.Address,
            request.City,
            request.PhoneNumber,
            request.Email,
            request.CreditLimit);

        await _clientRepository.SaveChangesAsync();

        return ClientResponse.FromEntity(client);
    }

    public async Task ActivateAsync(int id)
    {
        var client = await GetClientOrThrowAsync(id);

        client.Activate();

        await _clientRepository.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id)
    {
        var client = await GetClientOrThrowAsync(id);

        client.Deactivate();

        await _clientRepository.SaveChangesAsync();
    }

    private async Task EnsureTaxIdIsFreeAsync(string? taxId, int? excludeId = null)
    {
        // Se compara ya normalizado: "001-1234567-8" y "00112345678" son la misma cédula
        var normalized = ContactRules.NormalizeTaxId(taxId);

        if (normalized is not null && await _clientRepository.ExistsByTaxIdAsync(normalized, excludeId))
        {
            throw new ConflictException($"Ya existe un cliente con el RNC/cédula {normalized}.");
        }
    }

    private async Task<Client> GetClientOrThrowAsync(int id)
    {
        return await _clientRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No existe un cliente con id {id}.");
    }
}
