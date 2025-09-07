using Duman.Domain.Entities;

namespace Duman.Domain.Interfaces;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(Guid globalId, CancellationToken ct = default);
    Task<List<Player>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Player player, CancellationToken ct = default);
    Task<bool> BetAsync(Guid playerId, double amount);
    Task<bool> DepositAsync(Guid playerId, double amount);
    void Update(Player player);
    void Remove(Player player);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}