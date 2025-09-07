using EventAggregation.Domain.Entities;

namespace EventAggregation.Domain.Interfaces;

public interface IConfigRepository
{
    Task<List<Config>> GetAllAsync(CancellationToken ct = default);
}