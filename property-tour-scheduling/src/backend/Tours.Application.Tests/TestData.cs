using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Domain.Properties;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;

namespace Tours.Application.Tests;

internal static class TestData
{
    public const int AgentId = 1;

    public static readonly TimeZoneInfo Bogota = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    public static readonly BusinessHours Hours = BusinessHours.Default(Bogota);

    /// <summary>Monday 2030-01-07 08:00 Bogota (UTC-5).</summary>
    public static readonly DateTime Now = new(2030, 1, 7, 13, 0, 0, DateTimeKind.Utc);

    public static DateTime TomorrowAt(int localHour) =>
        new DateTime(2030, 1, 8, localHour, 0, 0, DateTimeKind.Utc).AddHours(5);

    /// <summary>A clock frozen at <see cref="Now"/>.</summary>
    public static FakeTimeProvider Clock() => new(new DateTimeOffset(Now));

    public static Property NewProperty(int id = 10, bool isActive = true) => new(id, $"Property {id}", "1 Main St", isActive);

    public static Prospect NewProspect(int agentId = AgentId, string email = "pat@mail.com") =>
        new Prospect(agentId, "Pat Prospect", email, null, Now);

    public static Tour NewTour(int localHour = 10) =>
        new Tour(AgentId, NewProperty(), NewProspect(), TomorrowAt(localHour), null, Hours, Now);
}
