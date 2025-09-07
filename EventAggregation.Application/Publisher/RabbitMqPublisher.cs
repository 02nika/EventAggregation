using System.Text;
using System.Text.Json;
using EventAggregation.Domain.Entities;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace EventAggregation.Application.Publisher;

public class RabbitMqPublisher
{
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly RabbitMqConfig _config;
    private readonly AsyncRetryPolicy _retryPolicy = Policy
        .Handle<AlreadyClosedException>()
        .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(2));
    public RabbitMqPublisher(IOptions<RabbitMqConfig> config)
    {
        _config = config.Value;
    }

    public async Task BuildAsync()
    {
        var factory = new ConnectionFactory
        {
            HostName = _config.HostName
        };
        _connection = await factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();
        
    }

    public async Task PublishAsync<T>(string queue, T message)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _channel.BasicPublishAsync(exchange: string.Empty, routingKey: queue, body: body);
        });
    }
}