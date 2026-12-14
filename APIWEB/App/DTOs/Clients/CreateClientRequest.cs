using System.ComponentModel.DataAnnotations;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.App.DTOs;

// El código no se envía: lo genera el sistema (CLI-000001…)
public class CreateClientRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(Client.NameMaxLength)]
    public string Name { get; set; } = string.Empty;

    // Opcional. RNC (9 dígitos) o cédula (11); se aceptan guiones
    public string? TaxId { get; set; }

    // Si no se envía, se asume Fisica
    [EnumDataType(typeof(TaxpayerType))]
    public TaxpayerType TaxpayerType { get; set; } = TaxpayerType.Fisica;

    [MaxLength(Client.AddressMaxLength)]
    public string? Address { get; set; }

    [MaxLength(Client.CityMaxLength)]
    public string? City { get; set; }

    [MaxLength(Client.PhoneNumberMaxLength)]
    public string? PhoneNumber { get; set; }

    [MaxLength(Client.EmailMaxLength)]
    public string? Email { get; set; }

    // Solo Admin o Supervisor pueden asignar un límite mayor que 0
    public decimal CreditLimit { get; set; }
}
