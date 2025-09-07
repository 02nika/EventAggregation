using EventAggregation.Infrastructure.Persistence.Context;
using Polly.Retry;

namespace EventAggregation.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static async Task<WebApplication> CreateDbTables(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var retryPolicy = scope.ServiceProvider.GetRequiredService<AsyncRetryPolicy>();

        await retryPolicy.ExecuteAsync(async () =>
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await db.Database.EnsureCreatedAsync();
        });

        return app;
    }
}