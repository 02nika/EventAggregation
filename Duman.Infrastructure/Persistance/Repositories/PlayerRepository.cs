using Duman.Domain.Entities;
using Duman.Domain.Interfaces;
using Duman.Infrastructure.Persistance.Context;
using Microsoft.EntityFrameworkCore;

namespace Duman.Infrastructure.Persistance.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly AppDbContext _db;

    public PlayerRepository(AppDbContext db) => _db = db;

    public async Task<Player?> GetByIdAsync(Guid globalId, CancellationToken ct = default) =>
        await _db.Players.FirstOrDefaultAsync(p => p.GlobalId == globalId, ct);

    public async Task<List<Player>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Players.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Player player, CancellationToken ct = default) =>
        await _db.Players.AddAsync(player, ct);

    public async Task<bool> BetAsync(Guid playerId, double amount)
    {
        var p = await _db.Players.FirstOrDefaultAsync(p => p.GlobalId == playerId);

        if (p is null || p.Amount - amount < 0) return false;

        p.Amount -= amount;
        
        return true;
    }
    
    public async Task<bool> DepositAsync(Guid playerId, double amount)
    {
        var p = await _db.Players.FirstOrDefaultAsync(p => p.GlobalId == playerId);

        if (p is null) return false;

        p.Amount += amount;
        
        return true;
    }
    
    public void Update(Player player) => _db.Players.Update(player);
    public void Remove(Player player) => _db.Players.Remove(player);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}