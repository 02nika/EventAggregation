using Duman.Domain.Constants;
using Duman.Domain.Entities;

namespace Duman.Domain.Interfaces;

public interface IConfigRepository
{
    Task<Config?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Config?> GetByKeyAsync(Guid subKey, EventTypes type, CancellationToken ct = default);
    Task<List<Config>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Config config, CancellationToken ct = default);
    void Update(Config config);
    void Remove(Config config);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}