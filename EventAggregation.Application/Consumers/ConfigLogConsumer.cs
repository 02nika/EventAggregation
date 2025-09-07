using System.Text;
using System.Text.Json;
using EventAggregation.Domain.Entities;
using EventAggregation.Domain.Interfaces;
using EventAggregation.Infrastructure.RabbitMq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventAggregation.Application.Consumers;

public class ConfigLogConsumer : BackgroundService
{
    private readonly RabbitMqConfig _config;
    private readonly IServiceProvider _serviceProvider;
    private readonly AsyncRetryPolicy _retryPolicy;
    private readonly RabbitMqConnection _rabbitMqConnection;

    public ConfigLogConsumer(IOptions<RabbitMqConfig> config, IServiceProvider serviceProvider, AsyncRetryPolicy retryPolicy, RabbitMqConnection rabbitMqConnection)
    {
        _serviceProvider = serviceProvider;
        _retryPolicy = retryPolicy;
        _rabbitMqConnection = rabbitMqConnection;
        _config = config.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var mongoRepo = scope.ServiceProvider.GetRequiredService<IConfigEventRepository>();

        await _retryPolicy.ExecuteAsync(async () =>
        {
            var channel = await _rabbitMqConnection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(_config.Config.Exchange, ExchangeType.Topic, durable: true,
                cancellationToken: stoppingToken);
            await channel.QueueDeclareAsync(queue: _config.Config.LogQueue, exclusive: false, autoDelete: false,
                arguments: null, cancellationToken: stoppingToken);
            await channel.QueueBindAsync(_config.Config.LogQueue, _config.Config.Exchange, _config.Config.LogRoutingKey,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                var config = JsonSerializer.Deserialize<ConfigEvent>(message);

                await mongoRepo.AddAsync(config);
            };

            await channel.BasicConsumeAsync(_config.Config.LogQueue, autoAck: true, consumer: consumer,
                cancellationToken: stoppingToken);
        });
    }
}