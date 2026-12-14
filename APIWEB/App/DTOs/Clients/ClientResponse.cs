using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.App.DTOs;

public class ClientResponse
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? TaxId { get; set; }

    public TaxpayerType TaxpayerType { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public decimal CreditLimit { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public static ClientResponse FromEntity(Client client) => new()
    {
        Id = client.Id,
        Code = client.Code,
        Name = client.Name,
        TaxId = client.TaxId,
        TaxpayerType = client.TaxpayerType,
        Address = client.Address,
        City = client.City,
        PhoneNumber = client.PhoneNumber,
        Email = client.Email,
        CreditLimit = client.CreditLimit,
        IsActive = client.IsActive,
        CreatedAt = client.CreatedAt
    };
}
