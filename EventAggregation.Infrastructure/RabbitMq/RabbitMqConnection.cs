using EventAggregation.Domain.Entities;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace EventAggregation.Infrastructure.RabbitMq;

public class RabbitMqConnection : IAsyncDisposable
{
    private readonly ConnectionFactory _factory;
    private IConnection? _connection;
    private bool _disposed;

    public RabbitMqConnection(IOptions<RabbitMqConfig> config)
    {
        _factory = new ConnectionFactory
        {
            HostName = config.Value.HostName
        };
    }

    public async Task<IConnection> GetConnectionAsync()
    {
        if (_connection == null || !_connection.IsOpen)
        {
            _connection = await _factory.CreateConnectionAsync();
        }

        return _connection;
    }

    public async Task<IChannel> CreateChannelAsync()
    {
        return await (await GetConnectionAsync()).CreateChannelAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        
        if (_connection != null)
        {
            if (_connection.IsOpen)
                await _connection.CloseAsync();

            _connection.Dispose();
        }

        _disposed = true;
    }
}