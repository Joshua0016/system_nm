using SistemaFacturacion.Domain.Common;

namespace SistemaFacturacion.Domain.Entities;

public class Supplier
{
    // Formato del código autogenerado: SUP-000001, SUP-000002…
    public const string CodePrefix = "SUP-";
    public const int CodeDigits = 6;

    public const int NameMaxLength = 150;
    public const int AddressMaxLength = 200;
    public const int PhoneNumberMaxLength = 20;
    public const int EmailMaxLength = 100;

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    // RNC (9 dígitos) o cédula (11 dígitos), guardado solo con dígitos
    public string? TaxId { get; private set; }

    public string Address { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    private Supplier()
    {
    }

    public Supplier(
        string code,
        string name,
        string? taxId,
        string address,
        string phoneNumber,
        string? email)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código es obligatorio.", nameof(code));

        Code = code.Trim();
        Update(name, taxId, address, phoneNumber, email);
    }

    // El código lo genera el sistema al crear y no se modifica
    public void Update(
        string name,
        string? taxId,
        string address,
        string phoneNumber,
        string? email)
    {
        Name = ContactRules.RequiredText(name, NameMaxLength, "El nombre");
        TaxId = ContactRules.NormalizeTaxId(taxId);
        Address = ContactRules.RequiredText(address, AddressMaxLength, "La dirección");
        PhoneNumber = ContactRules.RequiredText(phoneNumber, PhoneNumberMaxLength, "El teléfono");
        Email = ContactRules.NormalizeEmail(email, EmailMaxLength);
    }
}
