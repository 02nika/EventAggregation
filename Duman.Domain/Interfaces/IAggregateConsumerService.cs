namespace Duman.Domain.Interfaces;

public interface IAggregateConsumerService
{
    Task CreateConsumerAsync(Entities.Config config, CancellationToken cancellationToken);
}