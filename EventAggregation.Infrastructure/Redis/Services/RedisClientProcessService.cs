using StackExchange.Redis;

namespace EventAggregation.Infrastructure.Redis.Services;

public class RedisClientProcessService
{
    private readonly IDatabase _db;


    public RedisClientProcessService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task SavePlayerAsync(Guid subKey, Guid playerId)
    {
        await _db.SetAddAsync(subKey.ToString(), playerId.ToString());
    }

    public async Task<IEnumerable<string>> GetAllAsync(Guid subKey)
    {
        var members = await _db.SetMembersAsync(subKey.ToString());
        return members.Select(m => m.ToString());
    }
}