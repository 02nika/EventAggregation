using System.Text.Json;
using EventAggregation.Application.Publisher;
using EventAggregation.Domain.Entities;
using EventAggregation.Domain.Interfaces;
using EventAggregation.Infrastructure.Redis.Services;
using Microsoft.Extensions.Options;
using RewardsCalculatorWorker.Entities;

namespace RewardsCalculatorWorker;

public class Worker : BackgroundService
{
    private readonly RabbitMqConfig _rabbitMqConfig;
    private readonly WorkerConfig _workerConfig;
    private readonly RedisSortedSetService _sortedSetRedisService;
    private readonly RedisClientProcessService _redisClientProcess;
    private readonly IConfigRepository _configRepository;
    private readonly RabbitMqPublisher _publisher;

    public Worker(IOptions<RabbitMqConfig> config, IOptions<WorkerConfig> workerConfig, RedisSortedSetService sortedSetRedisService,
        RedisClientProcessService redisClientProcess, IConfigRepository configRepository, RabbitMqPublisher publisher)
    {
        _rabbitMqConfig = config.Value;
        _workerConfig = workerConfig.Value;
        _configRepository = configRepository;
        _publisher = publisher;
        _sortedSetRedisService = sortedSetRedisService;
        _redisClientProcess = redisClientProcess;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("Worker runs every {0} seconds", _workerConfig.IntervalSeconds);
            
            var configs = await _configRepository.GetAllAsync(stoppingToken);
            
            foreach (var config in configs)
            {
                var ruleDto = config.Rule.Deserialize<RuleDto>();

                if (config.SubscriberKey is null || config.EventType is null || ruleDto is null || ruleDto.Threshold <= 0 ||
                    ruleDto.PointsPerThreshold <= 0) continue;
            
                var playerIds = await _redisClientProcess.GetAllAsync((Guid)config.SubscriberKey);
                
                foreach (var playerId in playerIds)
                {
                    var score = await _sortedSetRedisService.GetClientAmountAsync(config.EventType, playerId);
                
                    Console.WriteLine("event type: {2} - playerid: {0} - score: {1}", playerId, score, config.EventType);
                
                    var times = CalculateThresholdTimes(score, ruleDto.Threshold);
                
                    if (times <= 0) continue;
                    
                    await DeductScoreAsync(config.EventType, playerId, times * ruleDto.Threshold);
                    var rewardDto = CreateReward(playerId, times, ruleDto.PointsPerThreshold);
                    
                    await PublishRewardAsync(config.SubscriberKey, rewardDto);
                }
            }
            
            await Task.Delay(_workerConfig.IntervalSeconds * 1000, stoppingToken);
        }
    }
    
    private int CalculateThresholdTimes(double? score, double threshold) => (int)(score / threshold);

    private async Task DeductScoreAsync(string eventType, string playerId, double amount)
    {
        await _sortedSetRedisService.AddAmountAsync(eventType, Guid.Parse(playerId), -amount);
    }

    private RewardDto CreateReward(string playerId, int times, double pointsPerThreshold) =>
        new()
        {
            PlayerId = Guid.Parse(playerId),
            Points = times * pointsPerThreshold
        };

    private async Task PublishRewardAsync(Guid? subscriberKey, RewardDto reward)
    {
        var queueName = $"{_rabbitMqConfig.Rewards.QueuePrefix}.{subscriberKey}";
        await _publisher.PublishAsync(queueName, reward);
    }
}