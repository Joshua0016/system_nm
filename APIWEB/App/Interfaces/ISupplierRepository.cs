using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.Interfaces;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(int id);

    Task<Supplier?> GetByCodeAsync(string code);

    Task<IReadOnlyList<Supplier>> GetAllAsync(string? search);

    Task<bool> ExistsByTaxIdAsync(string taxId, int? excludeId = null);

    Task<string> GetNextCodeAsync();

    Task AddAsync(Supplier supplier);

    Task SaveChangesAsync();
}
