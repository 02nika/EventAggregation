using StackExchange.Redis;

namespace EventAggregation.Infrastructure.Redis.Services;

public class RedisSortedSetService
{
    private readonly IDatabase _db;
    
    public RedisSortedSetService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }
    
    public async Task AddAmountAsync(string eventType, Guid playerId, double score)
    {
        await _db.SortedSetIncrementAsync(key: eventType, playerId.ToString(), (double)score);
    }
    
    public async Task<double?> GetClientAmountAsync(string eventType, string player)
    {
        var score = await _db.SortedSetScoreAsync(eventType, player);

        if (score is null) return null;
        
        return Math.Round((double)score, 2);
    }
    
    public async Task RemovePlayerAsync(string eventType, string player)
    {
        await _db.SortedSetRemoveAsync(eventType, player);
    }
}