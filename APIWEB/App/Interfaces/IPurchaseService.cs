using SistemaFacturacion.App.DTOs;

namespace SistemaFacturacion.App.Interfaces;

public interface IPurchaseService
{
    Task<IReadOnlyList<PurchaseResponse>> GetAllAsync(string? search, int? supplierId, int? productId);

    Task<PurchaseResponse> GetByIdAsync(int id);

    Task<CreatePurchaseResponse> CreateAsync(CreatePurchaseRequest request, int userId);
}
