using Coravel;
using Duman.Application.Jobs;
using Duman.Infrastructure.Persistance.Context;
using Duman.Infrastructure.Seeders;
using Polly.Retry;

namespace Duman.Client.Extensions;

public static class ApplicationBuilderExtensions
{
    public static async Task<WebApplication> CreateDbTables(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var retryPolicy = scope.ServiceProvider.GetRequiredService<AsyncRetryPolicy>();

        await retryPolicy.ExecuteAsync(async () =>
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var job = scope.ServiceProvider.GetRequiredService<ConfigProducerJob>();
        
            await db.Database.EnsureCreatedAsync();
            await DbSeeder.SeedAsync(db);
        
            await job.Invoke();
        });

        return app;
    }

    public static WebApplication CreateRewardsScheduler(this WebApplication app)
    {
        app.Services.UseScheduler(scheduler => { scheduler.Schedule<ConfigProducerJob>().EveryFifteenSeconds(); });

        return app;
    }
}