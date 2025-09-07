using System.Text.Json;
using Duman.Application.Interfaces;
using Duman.Application.Config;
using Duman.Application.Publisher;
using Duman.Domain.Dtos;
using Duman.Domain.Interfaces;
using Duman.Domain.Utilities;
using Microsoft.Extensions.Options;

namespace Duman.Application.Services;

public class ConfigService : IConfigService
{
    private readonly RabbitMqPublisher _publisher;
    private readonly RabbitMqConfig _config;
    private readonly IConfigRepository _configRepository;
    private readonly IAggregateConsumerService _consumerService;

    public ConfigService(RabbitMqPublisher publisher, IOptions<RabbitMqConfig> config, IConfigRepository configRepository, IAggregateConsumerService consumerService)
    {
        _publisher = publisher;
        _config = config.Value;
        _configRepository = configRepository;
        _consumerService = consumerService;
    }

    public async Task<List<Domain.Entities.Config>> GetAllAsync()
    {
        return await _configRepository.GetAllAsync();
    }

    public async Task<Guid> CreateAsync(ConfigDto configDto)
    {
        var filterJsonString = JsonSerializer.Serialize(configDto.Filters);
        var ruleJsonString = JsonSerializer.Serialize(configDto.Rule);

        var c = new Domain.Entities.Config
        {
            ProviderService = configDto.ProviderService,
            SubscriberService = configDto.SubscriberService,
            Owner = configDto.Owner,
            SubscriberKey = Guid.NewGuid(),
            EventType = configDto.EventType,
            Filters = JsonDocument.Parse(filterJsonString),
            Rule = JsonDocument.Parse(ruleJsonString)
        };
        
        await _configRepository.AddAsync(c);
        await _configRepository.SaveChangesAsync();

        await _consumerService.CreateConsumerAsync(c, CancellationToken.None);
        
        await _publisher.PublishAsync(_config.Config.Exchange, _config.Config.RoutingKey, c);

        return c.Id;
    }

    public async Task<Result> UpdateAsync(Guid id, ConfigUpdateDto config)
    {
        var c = await _configRepository.GetByIdAsync(id);
        if (c is null) return Result.Fail("Config not found");

        var filterJsonString = JsonSerializer.Serialize(config.Filters);
        var ruleJsonString = JsonSerializer.Serialize(config.Rule);

        c.ProviderService = config.ProviderService;
        c.SubscriberService = config.SubscriberService;
        c.Owner = config.Owner;
        c.EventType = config.EventType;
        c.Filters = JsonDocument.Parse(filterJsonString);
        c.Rule = JsonDocument.Parse(ruleJsonString);

        _configRepository.Update(c);
        await _configRepository.SaveChangesAsync();
        
        await _publisher.PublishAsync(_config.Config.Exchange, _config.Config.RoutingKey, c);

        return Result.Success();
    }
}