using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tours.Infrastructure.Seeding;

namespace Tours.Infrastructure;

public static class DatabaseInitializer
{
    /// <summary>Optionally migrates, then seeds demo data. Call once at startup.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var options = provider.GetRequiredService<IOptions<SeedOptions>>().Value;

        if (options.ApplyMigrations)
        {
            await provider.GetRequiredService<ToursDbContext>().Database.MigrateAsync(ct);
        }

        await provider.GetRequiredService<DemoDataSeeder>().SeedAsync(ct);
    }
}
