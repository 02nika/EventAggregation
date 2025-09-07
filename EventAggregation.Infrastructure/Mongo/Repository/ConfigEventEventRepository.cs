using EventAggregation.Domain.Entities;
using EventAggregation.Domain.Interfaces;
using MongoDB.Driver;

namespace EventAggregation.Infrastructure.Mongo.Repository;

public class ConfigEventEventRepository : IConfigEventRepository
{
    private readonly IMongoCollection<ConfigEvent> _collection;

    public ConfigEventEventRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<ConfigEvent>("ConfigEvents");
    }

    public async Task<List<ConfigEvent>> GetAllAsync() => await _collection.Find(_ => true).ToListAsync();

    public async Task AddAsync(ConfigEvent e) => await _collection.InsertOneAsync(e);
}