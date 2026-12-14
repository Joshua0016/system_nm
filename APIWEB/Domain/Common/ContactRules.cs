namespace SistemaFacturacion.Domain.Common;

// Validaciones compartidas por clientes y proveedores
public static class ContactRules
{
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

    public static string? NormalizeEmail(string? email, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        email = email.Trim();

        if (email.Length > maxLength)
            throw new ArgumentException($"El correo no puede superar {maxLength} caracteres.", nameof(email));

        var at = email.IndexOf('@');

        if (at <= 0 || at != email.LastIndexOf('@') || !email[(at + 1)..].Contains('.'))
            throw new ArgumentException("El correo no es válido.", nameof(email));

        return email;
    }

    public static string RequiredText(string? value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} es obligatorio.");

        return LimitLength(value.Trim(), maxLength, fieldName);
    }

    // Devuelve null si viene vacío
    public static string? OptionalText(string? value, int maxLength, string fieldName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : LimitLength(value.Trim(), maxLength, fieldName);
    }

    private static string LimitLength(string value, int maxLength, string fieldName)
    {
        if (value.Length > maxLength)
            throw new ArgumentException($"{fieldName} no puede superar {maxLength} caracteres.");

        return value;
    }
}
