using EventAggregation.Domain.Entities;
using EventAggregation.Domain.Interfaces;
using EventAggregation.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EventAggregation.Infrastructure.Persistence.Repositories;

public class ConfigRepository : IConfigRepository
{
    private readonly AppDbContext _db;

    public ConfigRepository(AppDbContext db) => _db = db;

    public async Task<List<Config>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Configs.AsNoTracking().ToListAsync(ct);
    }
}