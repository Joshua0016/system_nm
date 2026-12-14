using SistemaFacturacion.Domain.Common;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.Domain.Entities;

public class Client
{
    // Formato del código autogenerado: CLI-000001, CLI-000002…
    public const string CodePrefix = "CLI-";
    public const int CodeDigits = 6;

    public const int NameMaxLength = 150;
    public const int AddressMaxLength = 200;
    public const int CityMaxLength = 100;
    public const int PhoneNumberMaxLength = 20;
    public const int EmailMaxLength = 100;

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    // RNC (9 dígitos) o cédula (11 dígitos), guardado solo con dígitos
    public string? TaxId { get; private set; }

    public TaxpayerType TaxpayerType { get; private set; }

    public string? Address { get; private set; }

    public string? City { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string? Email { get; private set; }

    public decimal CreditLimit { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Client()
    {
    }

    public Client(
        string code,
        string name,
        string? taxId,
        TaxpayerType taxpayerType,
        string? address,
        string? city,
        string? phoneNumber,
        string? email,
        decimal creditLimit)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código es obligatorio.", nameof(code));

        Code = code.Trim();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;

        Update(name, taxId, taxpayerType, address, city, phoneNumber, email, creditLimit);
    }

    // El código lo genera el sistema al crear y no se modifica
    public void Update(
        string name,
        string? taxId,
        TaxpayerType taxpayerType,
        string? address,
        string? city,
        string? phoneNumber,
        string? email,
        decimal creditLimit)
    {
        if (!Enum.IsDefined(taxpayerType))
            throw new ArgumentException("El tipo de contribuyente no es válido.", nameof(taxpayerType));

        if (creditLimit < 0)
            throw new ArgumentException("El límite de crédito no puede ser negativo.", nameof(creditLimit));

        Name = ContactRules.RequiredText(name, NameMaxLength, "El nombre");
        TaxId = ContactRules.NormalizeTaxId(taxId);
        TaxpayerType = taxpayerType;
        Address = ContactRules.OptionalText(address, AddressMaxLength, "La dirección");
        City = ContactRules.OptionalText(city, CityMaxLength, "La ciudad");
        PhoneNumber = ContactRules.OptionalText(phoneNumber, PhoneNumberMaxLength, "El teléfono");
        Email = ContactRules.NormalizeEmail(email, EmailMaxLength);
        CreditLimit = Math.Round(creditLimit, 2);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
