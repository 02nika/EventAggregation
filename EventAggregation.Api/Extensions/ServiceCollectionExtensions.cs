using EventAggregation.Application.Publisher;
using EventAggregation.Domain.Entities;
using EventAggregation.Infrastructure.Mongo.Settings;
using EventAggregation.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Polly;
using Polly.Retry;
using StackExchange.Redis;

namespace EventAggregation.Api.Extensions;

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
                        Console.WriteLine("Message: {0}", exception.Message);
                        
                        Console.WriteLine(
                            $"[Retry {attempt}] Could not connect to RabbitMQ. Retrying in {timespan.TotalSeconds}s...");
                    }));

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
            publisher.BuildAsync().GetAwaiter().GetResult();
            return publisher;
        });

        return services;
    }
    
    public static IServiceCollection AddMongoConfiguration(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDbSettings"));

        return services;
    }
    
    public static IServiceCollection AddMongoDb(this IServiceCollection services)
    {
        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoClient(settings.ConnectionString);
        });
        return services;
    }
    
    public static IServiceCollection DIMongoDb(this IServiceCollection services)
    {
        services.AddScoped(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(settings.DatabaseName);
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