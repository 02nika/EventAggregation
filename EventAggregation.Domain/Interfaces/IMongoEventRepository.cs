using EventAggregation.Domain.Entities;

namespace EventAggregation.Domain.Interfaces;

public interface IMongoEventRepository
{
    Task<List<ClientEvent>> GetAllAsync();
    Task AddAsync(ClientEvent e);
}