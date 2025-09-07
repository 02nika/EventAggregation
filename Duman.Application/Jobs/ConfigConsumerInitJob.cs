using Duman.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Duman.Application.Jobs;

public class ConfigConsumerInitJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public ConfigConsumerInitJob(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var configRepository = scope.ServiceProvider.GetRequiredService<IConfigRepository>();
        var consumerService = scope.ServiceProvider.GetRequiredService<IAggregateConsumerService>();
        
        var configs = await configRepository.GetAllAsync(stoppingToken);

        foreach (var config in configs)
        {
            await consumerService.CreateConsumerAsync(config, stoppingToken);
        }
    }
}