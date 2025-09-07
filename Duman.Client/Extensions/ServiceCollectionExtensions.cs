using Duman.Application.Config;
using Duman.Application.Publisher;
using Duman.Infrastructure.Persistance.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace Duman.Client.Extensions;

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
            var retryPolicy = sp.GetRequiredService<AsyncRetryPolicy>();

            var publisher = new RabbitMqPublisher(config, retryPolicy);
            publisher.BuildAsync().GetAwaiter().GetResult();
            return publisher;
        });

        return services;
    }
    
    public static IServiceCollection AddPostgresSql(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetSection("PostgresSQL:ConnectionString").Value));
        
        return services;
    }
    
    public static IServiceCollection AddEnumSerialization(this IServiceCollection services)
    {
    
        services.AddControllers()
            .AddJsonOptions(opts =>
                opts.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

        return services;
    }

    

}
