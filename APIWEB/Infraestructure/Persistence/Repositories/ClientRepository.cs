using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.App.Exceptions;
using SistemaFacturacion.App.Interfaces;
using static SistemaFacturacion.Infrastructure.Persistence.Repositories.RepositoryHelpers;

namespace SistemaFacturacion.Infrastructure.Persistence.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await _context.Clients.FindAsync(id);
    }

    public async Task<Client?> GetByCodeAsync(string code)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.Code == code);
    }

    public async Task<IReadOnlyList<Client>> GetAllAsync(string? search, bool? isActive)
    {
        var query = _context.Clients.AsNoTracking();

        if (isActive is not null)
        {
            query = query.Where(c => c.IsActive == isActive);
        }

        // Cada palabra debe aparecer en el código, el nombre o el RNC/cédula
        foreach (var pattern in ToLikePatterns(search))
        {
            query = query.Where(c =>
                EF.Functions.Like(c.Code, pattern, LikeEscape) ||
                EF.Functions.Like(c.Name, pattern, LikeEscape) ||
                EF.Functions.Like(c.TaxId!, pattern, LikeEscape));
        }

        return await query
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<bool> ExistsByTaxIdAsync(string taxId, int? excludeId = null)
    {
        return await _context.Clients
            .AnyAsync(c => c.TaxId == taxId && (excludeId == null || c.Id != excludeId));
    }

    public async Task<string> GetNextCodeAsync()
    {
        return await RepositoryHelpers.GetNextCodeAsync(
            _context.Clients.Select(c => c.Code), Client.CodePrefix, Client.CodeDigits);
    }

    public async Task AddAsync(Client client)
    {
        await _context.Clients.AddAsync(client);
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
            throw new ConflictException("Otro usuario acaba de registrar un cliente con el mismo código o RNC. Intenta de nuevo.");
        }
    }
}
