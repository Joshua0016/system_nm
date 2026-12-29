namespace SistemaFacturacion.App.DTOs;

public class CreatePurchaseResponse
{
    public PurchaseResponse Purchase { get; set; } = null!;

    // Productos cuyo costo promedio cambió, para que el usuario decida si ajusta el precio
    public IReadOnlyList<ProductCostChange> CostChanges { get; set; } = [];
}

public class ProductCostChange
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductDescription { get; set; } = string.Empty;

    public decimal PreviousCost { get; set; }

    public decimal NewCost { get; set; }

    // Precio de venta actual; la compra no lo modifica
    public decimal Price { get; set; }
}
