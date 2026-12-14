using SistemaFacturacion.App.DTOs;

namespace SistemaFacturacion.App.Interfaces;

public interface IClientService
{
    Task<IReadOnlyList<ClientResponse>> GetAllAsync(string? search, bool? isActive);

    Task<ClientResponse> GetByIdAsync(int id);

    Task<ClientResponse> GetByCodeAsync(string code);

    Task<ClientResponse> CreateAsync(CreateClientRequest request);

    Task<ClientResponse> UpdateAsync(int id, UpdateClientRequest request);

    Task ActivateAsync(int id);

    Task DeactivateAsync(int id);
}
