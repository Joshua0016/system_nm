namespace SistemaFacturacion.Domain.Entities;

public class PurchaseDetail
{
    public const decimal DefaultTaxRate = 0.18m;

    public int Id { get; private set; }

    public int PurchaseId { get; private set; }

    public int ProductId { get; private set; }

    public decimal Quantity { get; private set; }

    // Tal como aparece en la factura del proveedor (con o sin ITBIS, según TaxIncluded)
    public decimal UnitCost { get; private set; }

    public bool TaxIncluded { get; private set; }

    public decimal TaxRate { get; private set; }

    // Costo sin ITBIS: es el que entra al costo promedio del producto
    public decimal NetUnitCost => TaxIncluded
        ? Round(UnitCost / (1 + TaxRate), 4)
        : UnitCost;

    public decimal Subtotal => TaxIncluded
        ? Round(Quantity * UnitCost / (1 + TaxRate), 2)
        : Round(Quantity * UnitCost, 2);

    // Con ITBIS incluido se resta del bruto para que la línea cuadre con la factura
    public decimal TaxAmount => TaxIncluded
        ? Round(Quantity * UnitCost, 2) - Subtotal
        : Round(Subtotal * TaxRate, 2);

    // Relaciones
    public Purchase Purchase { get; private set; } = null!;

    public Product Product { get; private set; } = null!;

    private PurchaseDetail()
    {
    }

    public PurchaseDetail(
        int productId,
        decimal quantity,
        decimal unitCost,
        bool taxIncluded,
        decimal taxRate)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        unitCost = Round(unitCost, 4);

        if (unitCost <= 0)
            throw new ArgumentException("El costo unitario debe ser mayor que cero.");

        if (taxRate is < 0 or > 1)
            throw new ArgumentException("La tasa de impuesto debe estar entre 0 y 1 (0.18 = 18 %).");

        ProductId = productId;
        Quantity = quantity;
        UnitCost = unitCost;
        TaxIncluded = taxIncluded;
        TaxRate = taxRate;
    }

    private static decimal Round(decimal value, int decimals)
    {
        return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
    }
}
