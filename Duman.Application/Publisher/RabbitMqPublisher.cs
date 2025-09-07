using System.Text;
using System.Text.Json;
using Duman.Application.Config;
using Microsoft.Extensions.Options;
using Polly.Retry;
using RabbitMQ.Client;

namespace Duman.Application.Publisher;

public class RabbitMqPublisher
{
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly RabbitMqConfig _config;
    private readonly AsyncRetryPolicy _retryPolicy;

    public RabbitMqPublisher(IOptions<RabbitMqConfig> config, AsyncRetryPolicy retryPolicy)
    {
        _retryPolicy = retryPolicy;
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
    
    public async Task PublishAsync<T>(string exchange, string routingKey, T message)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _channel.BasicPublishAsync(exchange: exchange, routingKey: routingKey, body: body);
        });
    }
}