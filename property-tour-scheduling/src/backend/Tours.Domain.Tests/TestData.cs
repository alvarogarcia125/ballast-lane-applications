using Tours.Domain.Properties;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;

namespace Tours.Domain.Tests;

internal static class TestData
{
    /// <summary>Bogota is UTC-5 all year (no DST), which keeps the hour math in tests obvious.</summary>
    public static readonly TimeZoneInfo Bogota = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    public static readonly BusinessHours Hours = BusinessHours.Default(Bogota);

    /// <summary>Monday 2030-01-07 08:00 Bogota.</summary>
    public static readonly DateTime Now = new(2030, 1, 7, 13, 0, 0, DateTimeKind.Utc);

    /// <summary>Local Bogota time on 2030-01-08 (tomorrow), as UTC.</summary>
    public static DateTime TomorrowAt(int hour, int minute = 0) =>
        new DateTime(2030, 1, 8, hour, minute, 0, DateTimeKind.Utc).AddHours(5);

    public static Property NewProperty(int id = 10, bool isActive = true) => new(id, $"Property {id}", "1 Main St", isActive);

    public static Prospect NewProspect(int agentId = 1, string email = "pat@mail.com") =>
        new Domain.Prospects.Prospect(agentId, "Pat Prospect", email, null, Now);

    public static Tour ScheduledTour(int agentId = 1) =>
        new Tour(agentId, NewProperty(), NewProspect(agentId), TomorrowAt(10), "Bring keys", Hours, Now);
}
