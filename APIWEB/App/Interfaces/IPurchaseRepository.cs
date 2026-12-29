using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.Interfaces;

public interface IPurchaseRepository
{
    // Incluye proveedor, usuario y productos
    Task<Purchase?> GetByIdAsync(int id);

    Task<IReadOnlyList<Purchase>> GetAllAsync(string? search, int? supplierId, int? productId);

    Task<bool> ExistsAsync(int supplierId, string invoiceNumber);

    Task AddAsync(Purchase purchase);

    Task AddMovementAsync(InventoryMovement movement);

    Task SaveChangesAsync();

    // Todo lo que haga la acción se guarda completo o no se guarda nada
    Task ExecuteInTransactionAsync(Func<Task> action);
}
