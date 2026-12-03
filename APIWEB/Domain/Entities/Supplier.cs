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
        Name = ValidateText(name, NameMaxLength, "El nombre");
        TaxId = NormalizeTaxId(taxId);
        Address = ValidateText(address, AddressMaxLength, "La dirección");
        PhoneNumber = ValidateText(phoneNumber, PhoneNumberMaxLength, "El teléfono");
        Email = NormalizeEmail(email);
    }

    // Acepta guiones y espacios ("1-01-12345-6"); devuelve null si viene vacío
    public static string? NormalizeTaxId(string? taxId)
    {
        if (string.IsNullOrWhiteSpace(taxId))
            return null;

        var digits = new string(taxId.Where(c => c is not ('-' or ' ')).ToArray());

        if (!digits.All(char.IsAsciiDigit) || digits.Length is not (9 or 11))
            throw new ArgumentException("El RNC debe tener 9 dígitos o la cédula 11.", nameof(taxId));

        return digits;
    }

    private static string? NormalizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        email = email.Trim();

        if (email.Length > EmailMaxLength)
            throw new ArgumentException($"El correo no puede superar {EmailMaxLength} caracteres.", nameof(email));

        var at = email.IndexOf('@');

        if (at <= 0 || at != email.LastIndexOf('@') || !email[(at + 1)..].Contains('.'))
            throw new ArgumentException("El correo no es válido.", nameof(email));

        return email;
    }

    private static string ValidateText(string value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} es obligatorio.");

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException($"{fieldName} no puede superar {maxLength} caracteres.");

        return value;
    }
}
