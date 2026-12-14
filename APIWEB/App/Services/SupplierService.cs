using SistemaFacturacion.App.DTOs;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using SistemaFacturacion.Domain.Common;
using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<IReadOnlyList<SupplierResponse>> GetAllAsync(string? search)
    {
        var suppliers = await _supplierRepository.GetAllAsync(search?.Trim());

        return suppliers.Select(SupplierResponse.FromEntity).ToList();
    }

    public async Task<SupplierResponse> GetByIdAsync(int id)
    {
        var supplier = await GetSupplierOrThrowAsync(id);

        return SupplierResponse.FromEntity(supplier);
    }

    public async Task<SupplierResponse> GetByCodeAsync(string code)
    {
        var supplier = await _supplierRepository.GetByCodeAsync(code.Trim())
            ?? throw new NotFoundException($"No existe un proveedor con código '{code}'.");

        return SupplierResponse.FromEntity(supplier);
    }

    public async Task<SupplierResponse> CreateAsync(CreateSupplierRequest request)
    {
        await EnsureTaxIdIsFreeAsync(request.TaxId);

        var supplier = new Supplier(
            await _supplierRepository.GetNextCodeAsync(),
            request.Name,
            request.TaxId,
            request.Address,
            request.PhoneNumber,
            request.Email);

        await _supplierRepository.AddAsync(supplier);
        await _supplierRepository.SaveChangesAsync();

        return SupplierResponse.FromEntity(supplier);
    }

    public async Task<SupplierResponse> UpdateAsync(int id, UpdateSupplierRequest request)
    {
        var supplier = await GetSupplierOrThrowAsync(id);

        await EnsureTaxIdIsFreeAsync(request.TaxId, excludeId: id);

        supplier.Update(
            request.Name,
            request.TaxId,
            request.Address,
            request.PhoneNumber,
            request.Email);

        await _supplierRepository.SaveChangesAsync();

        return SupplierResponse.FromEntity(supplier);
    }

    private async Task EnsureTaxIdIsFreeAsync(string? taxId, int? excludeId = null)
    {
        // Se compara ya normalizado: "1-01-12345-6" y "101123456" son el mismo RNC
        var normalized = ContactRules.NormalizeTaxId(taxId);

        if (normalized is not null && await _supplierRepository.ExistsByTaxIdAsync(normalized, excludeId))
        {
            throw new ConflictException($"Ya existe un proveedor con el RNC/cédula {normalized}.");
        }
    }

    private async Task<Supplier> GetSupplierOrThrowAsync(int id)
    {
        return await _supplierRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No existe un proveedor con id {id}.");
    }
}
