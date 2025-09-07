using Duman.Application.Config;
using Duman.Application.Publisher;
using Duman.Domain.Constants;
using Duman.Domain.Dtos;
using Duman.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Duman.Client.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class SimulateController : ControllerBase
{
    private readonly RabbitMqPublisher _publisher;
    private readonly IPlayerRepository _playerRepository;
    private readonly IConfigRepository _configRepository;
    private readonly RabbitMqConfig _config;
    
    public SimulateController(RabbitMqPublisher publisher, IOptions<RabbitMqConfig> config, IPlayerRepository playerRepository, IConfigRepository configRepository)
    {
        _publisher = publisher;
        _playerRepository = playerRepository;
        _configRepository = configRepository;
        _config = config.Value;
    }
    
    [HttpPost]
    public async Task<IActionResult> Start(int count)
    {
        var rand = new Random();
        
        var players = await _playerRepository.GetAllAsync();

        var configs = await _configRepository.GetAllAsync();

        for (var i = 0; i < count; i++)
        {
            var p = players[rand.Next(0, players.Count)];

            var c = configs[rand.Next(0, configs.Count)];

            var amount = Math.Round((decimal)rand.NextDouble() * 200, 2);

            var eventDto = new EventDto
            {
                EventId = Guid.NewGuid(),
                EventType = c.EventType,
                PlayerId = p.GlobalId,
                Amount = (double)amount,
                SubscriberKey = c.SubscriberKey,
                OccurredAt = DateTime.Now,
                Meta = new Dictionary<string, string>
                {
                    {
                        nameof(FilterKeys.Country).ToLower(), p.Country.ToString()
                    },
                    {
                        nameof(FilterKeys.Amount).ToLower(), amount.ToString()
                    }
                }
            };

            if (eventDto.EventType == nameof(EventTypes.Bet))
            {
                var success = await _playerRepository.BetAsync(eventDto.PlayerId, (double)amount);
                if (!success) continue;
            }
            else
            {
                var success = await _playerRepository.DepositAsync(eventDto.PlayerId, (double)amount);
                if (!success) continue;
            }

            await _playerRepository.SaveChangesAsync();
            
            await _publisher.PublishAsync(_config.Client.Exchange, _config.Client.RoutingKey, eventDto);
        }

        return Ok();
    }
}