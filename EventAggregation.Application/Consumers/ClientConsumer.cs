using System.Text;
using System.Text.Json;
using EventAggregation.Domain.Entities;
using EventAggregation.Infrastructure.Persistence.Context;
using EventAggregation.Infrastructure.RabbitMq;
using EventAggregation.Infrastructure.Redis.Services;
using EventAggregation.Shared.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventAggregation.Application.Consumers;

public class ClientConsumer : BackgroundService
{
    private readonly RabbitMqConfig _config;
    private readonly RedisSortedSetService _sortedSetRedisService;
    private readonly RedisClientProcessService _redisClientProcess;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AsyncRetryPolicy _retryPolicy;
    private readonly RabbitMqConnection _rabbitMqConnection;

    public ClientConsumer(IOptions<RabbitMqConfig> config, RedisSortedSetService sortedSetRedisService,
        RedisClientProcessService redisClientProcess, IServiceScopeFactory scopeFactory, AsyncRetryPolicy retryPolicy, RabbitMqConnection rabbitMqConnection)
    {
        _sortedSetRedisService = sortedSetRedisService;
        _redisClientProcess = redisClientProcess;
        _scopeFactory = scopeFactory;
        _retryPolicy = retryPolicy;
        _rabbitMqConnection = rabbitMqConnection;
        _config = config.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            var channel = await _rabbitMqConnection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(_config.Client.Exchange, ExchangeType.Topic, durable: true,
                cancellationToken: stoppingToken);
            await channel.QueueDeclareAsync(queue: _config.Client.Queue, exclusive: false, autoDelete: false,
                arguments: null, cancellationToken: stoppingToken);
            await channel.QueueBindAsync(_config.Client.Queue, _config.Client.Exchange, _config.Client.RoutingKey,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                var dto = JsonSerializer.Deserialize<ClientEvent>(message);

                Console.WriteLine("Message Received: EventType - {0}, SubscriberKey - {1}, PlayerId: {2}",  dto.EventType, dto.SubscriberKey, dto.PlayerId);
                
                if (!await MessageIsValidAsync(dto)) return;

                Console.WriteLine("Message Is Valid");
                
                await _sortedSetRedisService.AddAmountAsync(dto.EventType, dto.PlayerId, dto.Amount);

                Console.WriteLine("Amount Added");
                
                await _redisClientProcess.SavePlayerAsync((Guid)dto.SubscriberKey, dto.PlayerId);
                
                Console.WriteLine("Player saved!");
            };

            await channel.BasicConsumeAsync(_config.Client.Queue, autoAck: true, consumer: consumer,
                cancellationToken: stoppingToken);
        });
    }

    private async Task<bool> MessageIsValidAsync(ClientEvent? dto)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var config = await context.Configs.FirstOrDefaultAsync(c => c.SubscriberKey == dto.SubscriberKey);

        var filters = config.Filters.Deserialize<List<FilterDto>>();

        return FiltersIsValidAsync(filters, dto);
    }

    private bool FiltersIsValidAsync(List<FilterDto>? filters, ClientEvent? dto)
    {
        foreach (var filter in filters)
        {
            var expr = DictionaryExpression.BuildFilter<Dictionary<string, string>>(filter.Field, filter.Op, filter.Value);

            var func = expr.Compile();
            var result = func(dto.Meta);

            if (!result) return false;
        }

        return true;
    }
}