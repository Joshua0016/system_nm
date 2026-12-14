using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.App.Interfaces;

public interface IClientRepository
{
    Task<Client?> GetByIdAsync(int id);

    Task<Client?> GetByCodeAsync(string code);

    Task<IReadOnlyList<Client>> GetAllAsync(string? search, bool? isActive);

    Task<bool> ExistsByTaxIdAsync(string taxId, int? excludeId = null);

    Task<string> GetNextCodeAsync();

    Task AddAsync(Client client);

    Task SaveChangesAsync();
}
