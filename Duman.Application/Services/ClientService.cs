using Duman.Application.Config;
using Duman.Application.Interfaces;
using Duman.Application.Publisher;
using Duman.Domain.Constants;
using Duman.Domain.Dtos;
using Duman.Domain.Interfaces;
using Duman.Domain.Utilities;
using Microsoft.Extensions.Options;

namespace Duman.Application.Services;

public class ClientService : IClientService
{
    private readonly RabbitMqPublisher _publisher;
    private readonly IPlayerRepository _playerRepository;
    private readonly IConfigRepository _configRepository;
    private readonly RabbitMqConfig _config;

    public ClientService(RabbitMqPublisher publisher, IPlayerRepository playerRepository, IConfigRepository configRepository, IOptions<RabbitMqConfig> config)
    {
        _publisher = publisher;
        _playerRepository = playerRepository;
        _configRepository = configRepository;
        _config = config.Value;
    }

    public async Task<Result> BetAsync(BetDto dto)
    {
        var p = await _playerRepository.GetByIdAsync(dto.PlayerId);
        if (p is null) return Result.Fail("Player not found");

        var c = await _configRepository.GetByKeyAsync(dto.SubscriberKey, EventTypes.Bet);
        if (c is null) return Result.Fail("Configuration not found");
        
        var success = await _playerRepository.BetAsync(dto.PlayerId, dto.Amount);
        if (!success) return Result.Fail("Bet failed");
        
        var eventDto = new EventDto
        {
            EventId = Guid.NewGuid(),
            EventType = nameof(EventTypes.Bet),
            PlayerId = p.GlobalId,
            Amount = dto.Amount,
            SubscriberKey = dto.SubscriberKey,
            OccurredAt = DateTime.Now,
            Meta = new Dictionary<string, string>
            {
                {
                    nameof(FilterKeys.Country).ToLower(), p.Country.ToString()
                },
                {
                    nameof(FilterKeys.Amount).ToLower(), dto.Amount.ToString()
                }
            }
        };

        await _playerRepository.SaveChangesAsync();
        
        await _publisher.PublishAsync(_config.Client.Exchange, _config.Client.RoutingKey, eventDto);

        return Result.Success();
    }

    public async Task<Result> DepositAsync(DepositDto dto)
    {
        var p = await _playerRepository.GetByIdAsync(dto.PlayerId);
        if (p is null) return Result.Fail("Player not found");
        
        var c = await _configRepository.GetByKeyAsync(dto.SubscriberKey, EventTypes.Deposit);
        if (c is null) return Result.Fail("Bet failed");
        
        var success = await _playerRepository.DepositAsync(dto.PlayerId, dto.Amount);
        if (!success) return Result.Fail("Configuration not found");
        
        var eventDto = new EventDto
        {
            EventId = Guid.NewGuid(),
            EventType = nameof(EventTypes.Deposit),
            PlayerId = p.GlobalId,
            Amount = dto.Amount,
            SubscriberKey = dto.SubscriberKey,
            OccurredAt = DateTime.Now,
            Meta = new Dictionary<string, string>
            {
                {
                    nameof(FilterKeys.Country).ToLower(), p.Country.ToString()
                },
                {
                    nameof(FilterKeys.Amount).ToLower(), dto.Amount.ToString()
                }
            }
        };
        
        await _playerRepository.SaveChangesAsync();

        await _publisher.PublishAsync(_config.Client.Exchange, _config.Client.RoutingKey, eventDto);

        return Result.Success();
    }
}