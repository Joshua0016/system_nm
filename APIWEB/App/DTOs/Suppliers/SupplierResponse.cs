using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.DTOs;

public class SupplierResponse
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? TaxId { get; set; }

    public string Address { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string? Email { get; set; }

    public static SupplierResponse FromEntity(Supplier supplier) => new()
    {
        Id = supplier.Id,
        Code = supplier.Code,
        Name = supplier.Name,
        TaxId = supplier.TaxId,
        Address = supplier.Address,
        PhoneNumber = supplier.PhoneNumber,
        Email = supplier.Email
    };
}
