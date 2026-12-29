namespace SistemaFacturacion.Domain.Entities;

public class Purchase
{
    public const int InvoiceNumberMaxLength = 50;

    public int Id { get; private set; }

    // Número de la factura del proveedor; no se repite para un mismo proveedor
    public string InvoiceNumber { get; private set; } = string.Empty;

    public int SupplierId { get; private set; }

    public int UserId { get; private set; }

    // Totales calculados a partir de las líneas
    public decimal Subtotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal Total { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Relaciones
    public Supplier Supplier { get; private set; } = null!;

    public User User { get; private set; } = null!;

    public ICollection<PurchaseDetail> Details { get; private set; }
        = new List<PurchaseDetail>();

    private Purchase()
    {
    }

    public Purchase(
        string invoiceNumber,
        int supplierId,
        int userId)
    {
        InvoiceNumber = NormalizeInvoiceNumber(invoiceNumber);
        SupplierId = supplierId;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddDetail(PurchaseDetail detail)
    {
        Details.Add(detail);

        Subtotal += detail.Subtotal;
        TaxAmount += detail.TaxAmount;
        Total = Subtotal + TaxAmount;
    }

    // En mayúsculas para que "b01-1" y "B01-1" cuenten como la misma factura
    public static string NormalizeInvoiceNumber(string invoiceNumber)
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(invoiceNumber));

        invoiceNumber = invoiceNumber.Trim().ToUpperInvariant();

        if (invoiceNumber.Length > InvoiceNumberMaxLength)
            throw new ArgumentException(
                $"El número de factura no puede superar {InvoiceNumberMaxLength} caracteres.", nameof(invoiceNumber));

        return invoiceNumber;
    }
}
