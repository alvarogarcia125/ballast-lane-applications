using Microsoft.Extensions.Time.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Domain.Tours;
using Tours.Infrastructure.Seeding;
using Tours.Infrastructure.Security;

namespace Tours.Infrastructure.Tests;

public sealed class DemoDataSeederTests : IDisposable
{
    private readonly SqliteDb _db = new();

    public void Dispose() => _db.Dispose();

    private static DemoDataSeeder Seeder(Tours.Infrastructure.ToursDbContext ctx, bool enabled = true)
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(SqliteDb.Now));
        return new DemoDataSeeder(
            ctx,
            new Pbkdf2PasswordHasher(),
            SqliteDb.Hours,
            clock,
            Options.Create(new SeedOptions { DemoData = enabled }),
            NullLogger<DemoDataSeeder>.Instance);
    }

    [Fact]
    public async Task SeedAsync_CreatesDemoAgentsAndTours_OnlyOnce()
    {
        await using (var ctx = _db.NewContext())
        {
            await Seeder(ctx).SeedAsync();
        }

        await using (var ctx = _db.NewContext())
        {
            await Seeder(ctx).SeedAsync();
        }

        await using var check = _db.NewContext();
        Assert.Equal(2, (await check.Users.CountAsync()));
        Assert.Equal(6, (await check.Tours.CountAsync()));
        Assert.Equal(1, (await check.Tours.CountAsync(t => t.Status == TourStatus.Cancelled)));
        Assert.True((await check.Tours.AllAsync(t => t.ScheduledAt > SqliteDb.Now)));
    }

    [Fact]
    public async Task SeedAsync_DemoPasswordVerifies()
    {
        await using var ctx = _db.NewContext();
        await Seeder(ctx).SeedAsync();

        var demo = await ctx.Users.SingleAsync(u => u.Email == new SeedOptions().DemoAgentEmail);
        Assert.True(new Pbkdf2PasswordHasher().Verify(new SeedOptions().DemoAgentPassword, demo.Password));
    }

    [Fact]
    public async Task SeedAsync_Disabled_DoesNothing()
    {
        await using var ctx = _db.NewContext();
        await Seeder(ctx, enabled: false).SeedAsync();
        Assert.False((await ctx.Users.AnyAsync()));
    }
}
