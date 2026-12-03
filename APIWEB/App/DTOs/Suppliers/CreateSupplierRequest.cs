using System.ComponentModel.DataAnnotations;
using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.DTOs;

// El código no se envía: lo genera el sistema (SUP-000001…)
public class CreateSupplierRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(Supplier.NameMaxLength)]
    public string Name { get; set; } = string.Empty;

    // Opcional. RNC (9 dígitos) o cédula (11); se aceptan guiones
    public string? TaxId { get; set; }

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [MaxLength(Supplier.AddressMaxLength)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [MaxLength(Supplier.PhoneNumberMaxLength)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(Supplier.EmailMaxLength)]
    public string? Email { get; set; }
}
