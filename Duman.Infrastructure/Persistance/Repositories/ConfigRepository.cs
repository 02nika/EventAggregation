using Duman.Domain.Constants;
using Duman.Domain.Entities;
using Duman.Domain.Interfaces;
using Duman.Infrastructure.Persistance.Context;
using Microsoft.EntityFrameworkCore;

namespace Duman.Infrastructure.Persistance.Repositories;

public class ConfigRepository : IConfigRepository
{
    private readonly AppDbContext _db;

    public ConfigRepository(AppDbContext db) => _db = db;

    public async Task<Config?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Configs.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Config?> GetByKeyAsync(Guid subKey, EventTypes type, CancellationToken ct = default) =>
        await _db.Configs.FirstOrDefaultAsync(p => p.SubscriberKey == subKey &&  p.EventType == type.ToString(), ct);
    
    public async Task<List<Config>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Configs.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Config config, CancellationToken ct = default) =>
        await _db.Configs.AddAsync(config, ct);

    public void Update(Config config) => _db.Configs.Update(config);
    public void Remove(Config config) => _db.Configs.Remove(config);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}