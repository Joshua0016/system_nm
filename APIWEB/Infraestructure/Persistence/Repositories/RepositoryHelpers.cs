using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace SistemaFacturacion.Infrastructure.Persistence.Repositories;

// Utilidades compartidas por los repositorios
internal static class RepositoryHelpers
{
    public const string LikeEscape = "\\";

    private const int SqliteUniqueConstraintError = 2067;

    // Siguiente código secuencial: PRD-000001 → PRD-000002.
    // Con ceros a la izquierda el orden de texto coincide con el numérico
    public static async Task<string> GetNextCodeAsync(IQueryable<string> codes, string prefix, int digits)
    {
        var lastCode = await codes
            .Where(code => code.StartsWith(prefix))
            .MaxAsync(code => (string?)code);

        var lastNumber = lastCode is not null
            && int.TryParse(lastCode[prefix.Length..], out var number)
                ? number
                : 0;

        return $"{prefix}{(lastNumber + 1).ToString($"D{digits}")}";
    }

    // Divide la búsqueda en palabras y escapa % y _ para usarlas en LIKE
    public static IEnumerable<string> ToLikePatterns(string? search)
    {
        var terms = search?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];

        return terms.Select(term => $"%{EscapeLike(term)}%");
    }

    public static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqliteException
        {
            SqliteExtendedErrorCode: SqliteUniqueConstraintError
        };
    }

    private static string EscapeLike(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}
