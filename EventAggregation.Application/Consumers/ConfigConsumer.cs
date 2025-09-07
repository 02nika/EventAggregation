using System.Text;
using System.Text.Json;
using EventAggregation.Domain.Entities;
using EventAggregation.Infrastructure.Persistence.Context;
using EventAggregation.Infrastructure.RabbitMq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventAggregation.Application.Consumers;

public class ConfigConsumer : BackgroundService
{
    private readonly RabbitMqConfig _config;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AsyncRetryPolicy _retryPolicy;
    private readonly RabbitMqConnection _rabbitMqConnection;

    public ConfigConsumer(IOptions<RabbitMqConfig> config, IServiceScopeFactory scopeFactory,
        AsyncRetryPolicy retryPolicy, RabbitMqConnection rabbitMqConnection)
    {
        _config = config.Value;
        _scopeFactory = scopeFactory;
        _retryPolicy = retryPolicy;
        _rabbitMqConnection = rabbitMqConnection;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            var channel = await _rabbitMqConnection.CreateChannelAsync();
            
            await channel.ExchangeDeclareAsync(_config.Config.Exchange, ExchangeType.Topic, durable: true,
                cancellationToken: stoppingToken);
            await channel.QueueDeclareAsync(queue: _config.Config.Queue, exclusive: false, autoDelete: false,
                arguments: null, cancellationToken: stoppingToken);
            await channel.QueueBindAsync(_config.Config.Queue, _config.Config.Exchange, _config.Config.RoutingKey,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                var config = JsonSerializer.Deserialize<Config>(message);

                await SaveConfigAsync(config, stoppingToken);
            };

            await channel.BasicConsumeAsync(_config.Config.Queue, autoAck: true, consumer: consumer,
                cancellationToken: stoppingToken);
        });
    }

    private async Task SaveConfigAsync(Config? config, CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var current = await context.Configs.FirstOrDefaultAsync(c => c.Id == config.Id,
            cancellationToken: stoppingToken);

        if (current is null)
        {
            await context.Configs.AddAsync(config, stoppingToken);
        }
        else
        {
            current.ProviderService = config.ProviderService;
            current.SubscriberKey = config.SubscriberKey;
            current.Owner = config.Owner;
            current.SubscriberKey = config.SubscriberKey;
            current.SubscriberService = config.SubscriberService;
            current.EventType = config.EventType;
            current.Filters = config.Filters;
            current.Rule = config.Rule;
            context.Configs.Update(current);
        }

        await context.SaveChangesAsync(stoppingToken);
    }
}