using EventAggregation.Domain.Entities;
using EventAggregation.Domain.Interfaces;
using MongoDB.Driver;

namespace EventAggregation.Infrastructure.Mongo.Repository;

public class ClientMongoEventRepository : IMongoEventRepository
{
    private readonly IMongoCollection<ClientEvent> _collection;

    public ClientMongoEventRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<ClientEvent>("ClientEvents");
    }

    public async Task<List<ClientEvent>> GetAllAsync() => await _collection.Find(_ => true).ToListAsync();

    public async Task AddAsync(ClientEvent e) => await _collection.InsertOneAsync(e);
}