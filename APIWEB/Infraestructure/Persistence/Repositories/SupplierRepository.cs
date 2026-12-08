using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using static SistemaFacturacion.Infrastructure.Persistence.Repositories.RepositoryHelpers;

namespace SistemaFacturacion.Infrastructure.Persistence.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _context.Suppliers.FindAsync(id);
    }

    public async Task<Supplier?> GetByCodeAsync(string code)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Code == code);
    }

    public async Task<IReadOnlyList<Supplier>> GetAllAsync(string? search)
    {
        var query = _context.Suppliers.AsNoTracking();

        // Cada palabra debe aparecer en el código, el nombre o el RNC
        foreach (var pattern in ToLikePatterns(search))
        {
            query = query.Where(s =>
                EF.Functions.Like(s.Code, pattern, LikeEscape) ||
                EF.Functions.Like(s.Name, pattern, LikeEscape) ||
                EF.Functions.Like(s.TaxId!, pattern, LikeEscape));
        }

        return await query
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<bool> ExistsByTaxIdAsync(string taxId, int? excludeId = null)
    {
        return await _context.Suppliers
            .AnyAsync(s => s.TaxId == taxId && (excludeId == null || s.Id != excludeId));
    }

    public async Task<string> GetNextCodeAsync()
    {
        return await RepositoryHelpers.GetNextCodeAsync(
            _context.Suppliers.Select(s => s.Code), Supplier.CodePrefix, Supplier.CodeDigits);
    }

    public async Task AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            // Dos altas simultáneas pueden calcular el mismo código o registrar el mismo RNC
            throw new ConflictException("Otro usuario acaba de registrar un proveedor con el mismo código o RNC. Intenta de nuevo.");
        }
    }
}
