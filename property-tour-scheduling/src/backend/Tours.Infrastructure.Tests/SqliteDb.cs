using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tours.Domain.Properties;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;
using Tours.Domain.Users;

namespace Tours.Infrastructure.Tests;

/// <summary>
/// A real relational database in memory (SQLite), so unique and filtered indexes, FKs and seed data
/// are exercised without a SQL Server instance.
/// </summary>
public sealed class SqliteDb : IDisposable
{
    public static readonly TimeZoneInfo Bogota = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
    public static readonly BusinessHours Hours = BusinessHours.Default(Bogota);
    public static readonly DateTime Now = new(2030, 1, 7, 13, 0, 0, DateTimeKind.Utc); // Mon 08:00 Bogota

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public SqliteDb()
    {
        _connection.Open();
        using var db = NewContext();
        db.Database.EnsureCreated();
    }

    public static DateTime TomorrowAt(int localHour) =>
        new DateTime(2030, 1, 8, localHour, 0, 0, DateTimeKind.Utc).AddHours(5);

    /// <summary>A fresh context on the same database, like a new HTTP request.</summary>
    public ToursDbContext NewContext() =>
        new(new DbContextOptionsBuilder<ToursDbContext>().UseSqlite(_connection).Options);

    public async Task<User> AddAgentAsync(string email)
    {
        await using var db = NewContext();
        var user = new User(email, "hash", "Agent " + email, Now);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task<Tour> AddTourAsync(int agentId, int propertyId, int localHour, TourStatus? finalStatus = null, string prospectEmail = "pat@mail.com")
    {
        await using var db = NewContext();
        var property = await db.Properties.SingleAsync(p => p.Id == propertyId);
        var prospect = await db.Prospects.FirstOrDefaultAsync(p => p.AgentId == agentId && p.Email == prospectEmail)
            ?? new Prospect(agentId, "Pat", prospectEmail, null, Now);
        var tour = new Tour(agentId, property, prospect, TomorrowAt(localHour), null, Hours, Now);
        if (finalStatus is not null)
        {
            tour.MoveTo(finalStatus.Value, Now);
        }

        db.Tours.Add(tour);
        await db.SaveChangesAsync();
        return tour;
    }

    public void Dispose() => _connection.Dispose();
}
