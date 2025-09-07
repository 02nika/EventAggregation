using EventAggregation.Application.Publisher;
using EventAggregation.Domain.Entities;
using EventAggregation.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using RabbitMQ.Client.Exceptions;
using RewardsCalculatorWorker.Entities;
using StackExchange.Redis;

namespace RewardsCalculatorWorker.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRetryPolicy(this IServiceCollection services)
    {
        services.AddSingleton<AsyncRetryPolicy>(sp =>
            Policy.Handle<Exception>()
                .WaitAndRetryAsync(
                    retryCount: 5,
                    sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                    onRetry: (exception, timespan, attempt, context) =>
                    {
                        Console.WriteLine(
                            $"[Retry {attempt}] Could not connect to RabbitMQ. Retrying in {timespan.TotalSeconds}s...");
                    }));

        return services;
    }
    
    public static IServiceCollection AddWorkerConfiguration(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.Configure<WorkerConfig>(configuration.GetSection("WorkerSettings"));
        
        return services;
    }

    
    public static IServiceCollection AddRabbitConfiguration(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.Configure<RabbitMqConfig>(configuration.GetSection("RabbitMq"));
        
        return services;
    }
    
    public static IServiceCollection AddRabbitMq(this IServiceCollection services)
    {
        services.AddSingleton<RabbitMqPublisher>(sp =>
        {
            var config = sp.GetRequiredService<IOptions<RabbitMqConfig>>();
        
            var publisher = new RabbitMqPublisher(config);
    
            var retryPolicy = Policy
                .Handle<BrokerUnreachableException>()
                .Or<ConnectFailureException>()
                .WaitAndRetry(5, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                    (exception, timeSpan, retryCount, context) =>
                    {
                        Console.WriteLine($"RabbitMQ connection failed. Waiting {timeSpan} before retry {retryCount}...");
                    });

            retryPolicy.Execute(() =>
            {
                publisher.BuildAsync().GetAwaiter().GetResult();
            });

            Console.WriteLine("RabbitMq Connection Successful");
    
            return publisher;
        });

        return services;
    }
    
    public static IServiceCollection AddRedis(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var config = configuration.GetSection("RedisDbSettings:ConnectionString");
            return ConnectionMultiplexer.Connect(config.Value);
        });

        return services;
    }
    
    public static IServiceCollection AddPostgresSql(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetSection("PostgresSQL:ConnectionString").Value));

        return services;
    }
}