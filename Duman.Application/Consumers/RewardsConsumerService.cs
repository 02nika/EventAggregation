using System.Text;
using System.Text.Json;
using Duman.Application.Config;
using Duman.Application.RabbitMq;
using Duman.Domain.Dtos;
using Duman.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Duman.Application.Consumers;

public class RewardsConsumerService : IAggregateConsumerService
{
    private readonly RabbitMqConfig _config;
    private readonly IPlayerRepository _playerRepository;
    private readonly AsyncRetryPolicy _retryPolicy;
    private readonly RabbitMqConnection _rabbitMqConnection;

    public RewardsConsumerService(IOptions<RabbitMqConfig> config, IPlayerRepository playerRepository,
        AsyncRetryPolicy retryPolicy, RabbitMqConnection rabbitMqConnection)
    {
        _playerRepository = playerRepository;
        _retryPolicy = retryPolicy;
        _rabbitMqConnection = rabbitMqConnection;
        _config = config.Value;
    }

    public async Task CreateConsumerAsync(Domain.Entities.Config config, CancellationToken cancellationToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            var channel = await _rabbitMqConnection.CreateChannelAsync();

            var queueName = $"{_config.Rewards.QueuePrefix}.{config.SubscriberKey}";
            
            await channel.QueueDeclareAsync(queue: queueName, exclusive: false, autoDelete: false, arguments: null,
                cancellationToken: cancellationToken);
            
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var dto = JsonSerializer.Deserialize<RewardDto>(message);
            
                Console.WriteLine("Reward Consumed. amount: {0}, playerId: {1}", dto.Points, dto.PlayerId);
                
                await UpdatePlayerAsync(dto, cancellationToken);
            };
            
            await channel.BasicConsumeAsync(queueName, autoAck: true, consumer: consumer, cancellationToken);
        });
    }

    private async Task UpdatePlayerAsync(RewardDto? dto, CancellationToken cancellationToken)
    {
        var p = await _playerRepository.GetByIdAsync(dto.PlayerId, cancellationToken);
        p.Amount += dto.Points;

        _playerRepository.Update(p);
        await _playerRepository.SaveChangesAsync(cancellationToken);
    }
}