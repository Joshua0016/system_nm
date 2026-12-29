using SistemaFacturacion.App.DTOs;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.App.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;

    public PurchaseService(
        IPurchaseRepository purchaseRepository,
        IProductRepository productRepository,
        ISupplierRepository supplierRepository)
    {
        _purchaseRepository = purchaseRepository;
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
    }

    public async Task<IReadOnlyList<PurchaseResponse>> GetAllAsync(string? search, int? supplierId, int? productId)
    {
        var purchases = await _purchaseRepository.GetAllAsync(search?.Trim(), supplierId, productId);

        return purchases.Select(PurchaseResponse.FromEntity).ToList();
    }

    public async Task<PurchaseResponse> GetByIdAsync(int id)
    {
        var purchase = await _purchaseRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No existe una compra con id {id}.");

        return PurchaseResponse.FromEntity(purchase);
    }

    public async Task<CreatePurchaseResponse> CreateAsync(CreatePurchaseRequest request, int userId)
    {
        var purchase = new Purchase(request.InvoiceNumber, request.SupplierId, userId);

        foreach (var line in request.Details)
        {
            purchase.AddDetail(new PurchaseDetail(
                line.ProductId, line.Quantity, line.UnitCost, line.TaxIncluded, line.TaxRate));
        }

        var previousCosts = new Dictionary<Product, decimal>();

        await _purchaseRepository.ExecuteInTransactionAsync(async () =>
        {
            await EnsureCanRegisterAsync(purchase);

            // Se guarda primero para tener el id que referencian los movimientos
            await _purchaseRepository.AddAsync(purchase);

            var received = new List<(Product Product, decimal Quantity, decimal StockBefore)>();

            foreach (var detail in purchase.Details)
            {
                var product = await GetProductOrThrowAsync(detail.ProductId);

                previousCosts.TryAdd(product, product.Cost);
                received.Add((product, detail.Quantity, product.Stock));

                product.ReceivePurchase(detail.Quantity, detail.NetUnitCost);
            }

            await _purchaseRepository.SaveChangesAsync();

            foreach (var (product, quantity, stockBefore) in received)
            {
                await _purchaseRepository.AddMovementAsync(new InventoryMovement(
                    product.Id,
                    userId,
                    InventoryMovementType.Entry,
                    InventoryMovementConcept.Purchase,
                    quantity,
                    stockBefore,
                    stockBefore + quantity,
                    purchase.Id));
            }

            await _purchaseRepository.SaveChangesAsync();
        });

        return new CreatePurchaseResponse
        {
            Purchase = await GetByIdAsync(purchase.Id),
            CostChanges = previousCosts
                .Where(entry => entry.Key.Cost != entry.Value)
                .Select(entry => new ProductCostChange
                {
                    ProductId = entry.Key.Id,
                    ProductCode = entry.Key.Code,
                    ProductDescription = entry.Key.Description,
                    PreviousCost = entry.Value,
                    NewCost = entry.Key.Cost,
                    Price = entry.Key.Price
                })
                .ToList()
        };
    }

    private async Task EnsureCanRegisterAsync(Purchase purchase)
    {
        if (await _supplierRepository.GetByIdAsync(purchase.SupplierId) is null)
        {
            throw new NotFoundException($"No existe un proveedor con id {purchase.SupplierId}.");
        }

        if (await _purchaseRepository.ExistsAsync(purchase.SupplierId, purchase.InvoiceNumber))
        {
            throw new ConflictException(
                $"La factura {purchase.InvoiceNumber} de este proveedor ya está registrada.");
        }
    }

    private async Task<Product> GetProductOrThrowAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No existe un producto con id {id}.");
    }
}
