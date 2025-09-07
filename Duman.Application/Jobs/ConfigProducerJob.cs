using Coravel.Invocable;
using Duman.Application.Config;
using Duman.Application.Publisher;
using Duman.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace Duman.Application.Jobs;

public class ConfigProducerJob : IInvocable
{
    private readonly RabbitMqPublisher _publisher;
    private readonly IConfigRepository _configRepository;
    private readonly RabbitMqConfig _config;

    public ConfigProducerJob(IOptions<RabbitMqConfig> config, RabbitMqPublisher publisher,
        IConfigRepository configRepository)
    {
        _publisher = publisher;
        _configRepository = configRepository;
        _config = config.Value;
    }

    public async Task Invoke()
    {
        var configs = await _configRepository.GetAllAsync();

        Console.WriteLine("Producing configs");

        foreach (var c in configs)
        {
            Console.WriteLine("eventType: {0} - SubscriberKey: {1} - Id: {2}", c.EventType, c.SubscriberKey, c.Id);
            
            await _publisher.PublishAsync(_config.Config.Exchange, _config.Config.RoutingKey, c);
        }
    }
}