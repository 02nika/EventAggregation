using EventAggregation.Domain.Entities;

namespace EventAggregation.Domain.Interfaces;

public interface IConfigEventRepository
{
    Task<List<ConfigEvent>> GetAllAsync();
    Task AddAsync(ConfigEvent e);
}