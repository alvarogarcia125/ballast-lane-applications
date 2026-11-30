using Tours.Domain.Tours;
using Tours.Infrastructure.Repositories;

namespace Tours.Infrastructure.Tests;

public sealed class TourRepositoryTests : IDisposable
{
    private readonly SqliteDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task ListForAgentAsync_ReturnsOnlyOwnTours_OrderedByDate_WithDetails()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        var bob = await _db.AddAgentAsync("bob@x.com");
        await _db.AddTourAsync(ana.Id, 1, 15);
        await _db.AddTourAsync(ana.Id, 2, 9);
        await _db.AddTourAsync(bob.Id, 3, 10);

        await using var ctx = _db.NewContext();
        var list = await new TourRepository(ctx).ListForAgentAsync(ana.Id, null, CancellationToken.None);

        Assert.Equal(new[] { SqliteDb.TomorrowAt(9), SqliteDb.TomorrowAt(15) }, list.Select(t => t.ScheduledAt));
        Assert.All(list, t => Assert.True(t.AgentId == ana.Id && t.Property != null && t.Prospect != null));
    }

    [Fact]
    public async Task ListForAgentAsync_FiltersByStatus()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        await _db.AddTourAsync(ana.Id, 1, 9);
        await _db.AddTourAsync(ana.Id, 1, 10, TourStatus.Completed);
        await _db.AddTourAsync(ana.Id, 1, 11, TourStatus.Cancelled);

        await using var ctx = _db.NewContext();
        var list = await new TourRepository(ctx).ListForAgentAsync(ana.Id, TourStatus.Completed, CancellationToken.None);

        Assert.Equal(TourStatus.Completed, Assert.Single(list).Status);
    }

    [Fact]
    public async Task GetForAgentAsync_OtherAgentsTour_ReturnsNull()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        var bob = await _db.AddAgentAsync("bob@x.com");
        var tour = await _db.AddTourAsync(ana.Id, 1, 9);

        await using var ctx = _db.NewContext();
        var repo = new TourRepository(ctx);

        Assert.Null((await repo.GetForAgentAsync(tour.Id, bob.Id, CancellationToken.None)));
        Assert.NotNull((await repo.GetForAgentAsync(tour.Id, ana.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task IsSlotTakenAsync_IgnoresCancelledAndTheExcludedTour()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        var live = await _db.AddTourAsync(ana.Id, 1, 9);
        await _db.AddTourAsync(ana.Id, 1, 10, TourStatus.Cancelled);

        await using var ctx = _db.NewContext();
        var repo = new TourRepository(ctx);

        Assert.True((await repo.IsSlotTakenAsync(1, SqliteDb.TomorrowAt(9), null, CancellationToken.None)));
        Assert.False((await repo.IsSlotTakenAsync(1, SqliteDb.TomorrowAt(9), live.Id, CancellationToken.None)));
        Assert.False((await repo.IsSlotTakenAsync(1, SqliteDb.TomorrowAt(10), null, CancellationToken.None)));
        Assert.False((await repo.IsSlotTakenAsync(2, SqliteDb.TomorrowAt(9), null, CancellationToken.None)));
    }

    [Fact]
    public async Task GetBookedStartsAsync_ReturnsLiveToursInRange_AcrossAgents()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        var bob = await _db.AddAgentAsync("bob@x.com");
        await _db.AddTourAsync(ana.Id, 1, 9);
        await _db.AddTourAsync(bob.Id, 1, 12, prospectEmail: "q@mail.com");
        await _db.AddTourAsync(ana.Id, 1, 13, TourStatus.Cancelled);
        await _db.AddTourAsync(ana.Id, 2, 14);

        await using var ctx = _db.NewContext();
        var booked = await new TourRepository(ctx).GetBookedStartsAsync(
            1, SqliteDb.TomorrowAt(9), SqliteDb.TomorrowAt(18), CancellationToken.None);

        Assert.Equal(new[] { SqliteDb.TomorrowAt(9), SqliteDb.TomorrowAt(12) }, booked.OrderBy(x => x));
    }
}
