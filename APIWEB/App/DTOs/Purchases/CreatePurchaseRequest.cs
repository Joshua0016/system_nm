using System.ComponentModel.DataAnnotations;
using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.DTOs;

// El usuario sale del token y los totales los calcula el sistema
public class CreatePurchaseRequest
{
    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    [MaxLength(Purchase.InvoiceNumberMaxLength)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public int SupplierId { get; set; }

    [Required(ErrorMessage = "La compra debe tener al menos un producto.")]
    [MinLength(1, ErrorMessage = "La compra debe tener al menos un producto.")]
    public List<CreatePurchaseDetailRequest> Details { get; set; } = [];
}

public class CreatePurchaseDetailRequest
{
    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    // Tal como aparece en la factura del proveedor
    public decimal UnitCost { get; set; }

    // true si UnitCost ya trae el ITBIS
    public bool TaxIncluded { get; set; }

    // 0.18 = 18 %; 0 para productos exentos
    public decimal TaxRate { get; set; } = PurchaseDetail.DefaultTaxRate;
}
