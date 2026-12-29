using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using static SistemaFacturacion.Infrastructure.Persistence.Repositories.RepositoryHelpers;

namespace SistemaFacturacion.Infrastructure.Persistence.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly AppDbContext _context;

    public PurchaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Purchase?> GetByIdAsync(int id)
    {
        return await WithRelations()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Purchase>> GetAllAsync(string? search, int? supplierId, int? productId)
    {
        var query = WithRelations();

        if (supplierId is not null)
        {
            query = query.Where(p => p.SupplierId == supplierId);
        }

        if (productId is not null)
        {
            query = query.Where(p => p.Details.Any(d => d.ProductId == productId));
        }

        // Cada palabra debe aparecer en el número de factura o el nombre del proveedor
        foreach (var pattern in ToLikePatterns(search))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.InvoiceNumber, pattern, LikeEscape) ||
                EF.Functions.Like(p.Supplier.Name, pattern, LikeEscape));
        }

        return await query
            .OrderByDescending(p => p.Id)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int supplierId, string invoiceNumber)
    {
        return await _context.Purchases
            .AnyAsync(p => p.SupplierId == supplierId && p.InvoiceNumber == invoiceNumber);
    }

    public async Task AddAsync(Purchase purchase)
    {
        await _context.Purchases.AddAsync(purchase);
    }

    public async Task AddMovementAsync(InventoryMovement movement)
    {
        await _context.InventoryMovements.AddAsync(movement);
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new ConflictException("Esa factura de este proveedor ya está registrada.");
        }
    }

    public async Task ExecuteInTransactionAsync(Func<Task> action)
    {
        // En SQLite bloquea a otros escritores desde el inicio: dos compras simultáneas
        // del mismo producto no se pisan el stock ni el costo. Sin Commit se revierte
        await using var transaction = await _context.Database.BeginTransactionAsync();

        await action();

        await transaction.CommitAsync();
    }

    private IQueryable<Purchase> WithRelations()
    {
        return _context.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.User)
            .Include(p => p.Details)
                .ThenInclude(d => d.Product);
    }
}
