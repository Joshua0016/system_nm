using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.DTOs;

public class PurchaseResponse
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string UserFullName { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; }

    public IReadOnlyList<PurchaseDetailResponse> Details { get; set; } = [];

    // Requiere Supplier, User y Details.Product cargados
    public static PurchaseResponse FromEntity(Purchase purchase) => new()
    {
        Id = purchase.Id,
        InvoiceNumber = purchase.InvoiceNumber,
        SupplierId = purchase.SupplierId,
        SupplierName = purchase.Supplier.Name,
        UserId = purchase.UserId,
        UserFullName = purchase.User.FullName,
        Subtotal = purchase.Subtotal,
        TaxAmount = purchase.TaxAmount,
        Total = purchase.Total,
        CreatedAt = purchase.CreatedAt,
        Details = purchase.Details.Select(PurchaseDetailResponse.FromEntity).ToList()
    };
}

public class PurchaseDetailResponse
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductDescription { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public bool TaxIncluded { get; set; }

    public decimal TaxRate { get; set; }

    // Sin ITBIS; sirve para comparar proveedores entre sí
    public decimal NetUnitCost { get; set; }

    public decimal Subtotal { get; set; }

    public decimal TaxAmount { get; set; }

    public static PurchaseDetailResponse FromEntity(PurchaseDetail detail) => new()
    {
        ProductId = detail.ProductId,
        ProductCode = detail.Product.Code,
        ProductDescription = detail.Product.Description,
        Quantity = detail.Quantity,
        UnitCost = detail.UnitCost,
        TaxIncluded = detail.TaxIncluded,
        TaxRate = detail.TaxRate,
        NetUnitCost = detail.NetUnitCost,
        Subtotal = detail.Subtotal,
        TaxAmount = detail.TaxAmount
    };
}
