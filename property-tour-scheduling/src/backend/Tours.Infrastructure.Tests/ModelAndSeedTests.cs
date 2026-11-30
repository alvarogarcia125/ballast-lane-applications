using Microsoft.EntityFrameworkCore;
using Tours.Domain.Tours;

namespace Tours.Infrastructure.Tests;

public sealed class ModelAndSeedTests : IDisposable
{
    private readonly SqliteDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task TourStatuses_AreSeededFromTheEnum()
    {
        await using var db = _db.NewContext();
        var statuses = await db.TourStatuses.OrderBy(s => s.Id).ToListAsync();

        Assert.Equal(new[]
{
            ((byte)1, "Scheduled", false),
            ((byte)2, "Completed", true),
            ((byte)3, "Cancelled", true),
        }, statuses.Select(s => ((byte)s.Id, s.Name, s.IsFinal)));
    }

    [Fact]
    public async Task Properties_AreSeeded_WithOneInactive()
    {
        await using var db = _db.NewContext();
        Assert.Equal(6, (await db.Properties.CountAsync()));
        Assert.Equal(1, (await db.Properties.CountAsync(p => !p.IsActive)));
    }

    [Fact]
    public async Task DateTimes_RoundTripAsUtc()
    {
        var agent = await _db.AddAgentAsync("a@x.com");
        var tour = await _db.AddTourAsync(agent.Id, 1, 10);

        await using var db = _db.NewContext();
        var loaded = await db.Tours.SingleAsync(t => t.Id == tour.Id);

        Assert.Equal(DateTimeKind.Utc, loaded.ScheduledAt.Kind);
        Assert.Equal(SqliteDb.TomorrowAt(10), loaded.ScheduledAt);
        Assert.Equal(TourStatus.Scheduled, loaded.Status);
    }
}
