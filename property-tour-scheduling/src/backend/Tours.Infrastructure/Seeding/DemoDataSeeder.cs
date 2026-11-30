using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tours.Application.Interfaces;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;
using Tours.Domain.Users;

namespace Tours.Infrastructure.Seeding;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    /// <summary>Apply pending EF Core migrations on startup (handy for the demo; off in tests).</summary>
    public bool ApplyMigrations { get; set; }

    public bool DemoData { get; set; } = true;

    public string DemoAgentEmail { get; set; } = "demo.agent@toursdemo.dev";

    public string DemoAgentPassword { get; set; } = "Demo1234!";

    public string SecondAgentEmail { get; set; } = "second.agent@toursdemo.dev";
}

/// <summary>
/// Creates the demo agents and a handful of upcoming tours. Statuses and properties come from
/// HasData in the migrations; this only adds rows that depend on "now" or on password hashing.
/// Idempotent: does nothing once the demo agent exists.
/// </summary>
public sealed partial class DemoDataSeeder(
    ToursDbContext db,
    IPasswordHasher hasher,
    BusinessHours hours,
    TimeProvider timeProvider,
    IOptions<SeedOptions> options,
    ILogger<DemoDataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        var seed = options.Value;
        if (!seed.DemoData || await db.Users.AnyAsync(u => u.Email == seed.DemoAgentEmail, ct))
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var demo = new User(seed.DemoAgentEmail, hasher.Hash(seed.DemoAgentPassword), "Dana Demo", now);
        var second = new User(seed.SecondAgentEmail, hasher.Hash(seed.DemoAgentPassword), "Sam Second", now);
        db.Users.AddRange(demo, second);
        await db.SaveChangesAsync(ct);

        var properties = await db.Properties.Where(p => p.IsActive).OrderBy(p => p.Id).ToListAsync(ct);
        var jamie = new Prospect(demo.Id, "Jamie Rivera", "jamie.rivera@example.com", "+1 512 555 0142", now);
        var morgan = new Prospect(demo.Id, "Morgan Lee", "morgan.lee@example.com", null, now);
        var taylor = new Prospect(second.Id, "Taylor Kim", "taylor.kim@example.com", null, now);
        db.Prospects.AddRange(jamie, morgan, taylor);

        var days = NextBusinessDays(now, 3);
        var tours = new[]
        {
            new Tour(demo.Id, properties[0], jamie, At(days[0], 10), "Interested in a 2-bedroom unit.", hours, now),
            new Tour(demo.Id, properties[1], morgan, At(days[0], 14), null, hours, now),
            new Tour(demo.Id, properties[2], jamie, At(days[1], 11), "Second visit, bring parking info.", hours, now),
            new Tour(demo.Id, properties[0], morgan, At(days[2], 16), null, hours, now),
            new Tour(demo.Id, properties[3], morgan, At(days[1], 9), "Prospect asked to reschedule later.", hours, now),

            // Another agent's tour: visible in the slots endpoint, but 404 for the demo agent.
            new Tour(second.Id, properties[0], taylor, At(days[0], 11), null, hours, now),
        };
        tours[^2].MoveTo(TourStatus.Cancelled, now);
        db.Tours.AddRange(tours);
        await db.SaveChangesAsync(ct);

        LogSeeded(logger, seed.DemoAgentEmail, tours.Length);
    }

    private DateTime At(DateOnly localDate, int hour) =>
        TimeZoneInfo.ConvertTimeToUtc(localDate.ToDateTime(new TimeOnly(hour, 0)), hours.TimeZone);

    private List<DateOnly> NextBusinessDays(DateTime nowUtc, int count)
    {
        var day = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(nowUtc, hours.TimeZone));
        var result = new List<DateOnly>();
        while (result.Count < count)
        {
            day = day.AddDays(1);
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                result.Add(day);
            }
        }

        return result;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Seeded demo agent {Email} with {Count} tours.")]
    private static partial void LogSeeded(ILogger logger, string email, int count);
}
