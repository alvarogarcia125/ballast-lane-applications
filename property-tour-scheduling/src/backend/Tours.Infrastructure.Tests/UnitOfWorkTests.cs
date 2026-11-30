using Microsoft.EntityFrameworkCore;
using Tours.Application.Exceptions;
using Tours.Domain.Tours;
using Tours.Domain.Users;

namespace Tours.Infrastructure.Tests;

public sealed class UnitOfWorkTests : IDisposable
{
    private readonly SqliteDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task DoubleBooking_ThatSkipsThePreCheck_IsStoppedByTheIndex()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        await _db.AddTourAsync(ana.Id, 1, 9);

        await using var ctx = _db.NewContext();
        var property = await ctx.Properties.SingleAsync(p => p.Id == 1);
        var prospect = await ctx.Prospects.FirstAsync();
        ctx.Tours.Add(new Tour(ana.Id, property, prospect, SqliteDb.TomorrowAt(9), null, SqliteDb.Hours, SqliteDb.Now));

        var ex = await Assert.ThrowsAsync<ConflictException>(() => new UnitOfWork(ctx).SaveChangesAsync(CancellationToken.None));
        Assert.Equal(UnitOfWork.ConflictCode, ex.Code);
    }

    [Fact]
    public async Task CancelledTour_FreesTheSlot()
    {
        var ana = await _db.AddAgentAsync("ana@x.com");
        await _db.AddTourAsync(ana.Id, 1, 9, TourStatus.Cancelled);

        Assert.Null(await Record.ExceptionAsync(() => _db.AddTourAsync(ana.Id, 1, 9)));
    }

    [Fact]
    public async Task DuplicateEmail_ThatSkipsThePreCheck_IsStoppedByTheIndex()
    {
        await _db.AddAgentAsync("ana@x.com");

        await using var ctx = _db.NewContext();
        ctx.Users.Add(new User("ana@x.com", "hash", "Ana Again", SqliteDb.Now));

        var ex = await Assert.ThrowsAsync<ConflictException>(() => new UnitOfWork(ctx).SaveChangesAsync(CancellationToken.None));
        Assert.Equal(UnitOfWork.ConflictCode, ex.Code);
    }
}
