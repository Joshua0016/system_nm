using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using static SistemaFacturacion.Infrastructure.Persistence.Repositories.RepositoryHelpers;

namespace SistemaFacturacion.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product?> GetByCodeAsync(string code)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.Code == code);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(string? search)
    {
        var query = _context.Products.AsNoTracking();

        // Cada palabra debe aparecer en el código, la referencia o la descripción:
        // "tubo pvc" encuentra "Tubo de PVC". LIKE en SQLite ignora mayúsculas solo en ASCII
        foreach (var pattern in ToLikePatterns(search))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.Code, pattern, LikeEscape) ||
                EF.Functions.Like(p.Reference, pattern, LikeEscape) ||
                EF.Functions.Like(p.Description, pattern, LikeEscape));
        }

        return await query
            .OrderBy(p => p.Description)
            .ToListAsync();
    }

    public async Task<string> GetNextCodeAsync()
    {
        return await RepositoryHelpers.GetNextCodeAsync(
            _context.Products.Select(p => p.Code), Product.CodePrefix, Product.CodeDigits);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            // Dos altas simultáneas pueden calcular el mismo código siguiente
            throw new ConflictException("Otro usuario acaba de crear un producto con el mismo código. Intenta de nuevo.");
        }
    }
}
