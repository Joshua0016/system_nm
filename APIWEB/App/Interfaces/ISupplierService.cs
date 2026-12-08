using SistemaFacturacion.App.DTOs;

namespace SistemaFacturacion.App.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierResponse>> GetAllAsync(string? search);

    Task<SupplierResponse> GetByIdAsync(int id);

    Task<SupplierResponse> GetByCodeAsync(string code);

    Task<SupplierResponse> CreateAsync(CreateSupplierRequest request);

    Task<SupplierResponse> UpdateAsync(int id, UpdateSupplierRequest request);
}
