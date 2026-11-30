using Tours.Domain.Helpers;

namespace Tours.Domain.Tours;

/// <summary>
/// Tours last one hour and start on the hour, between <see cref="OpensAt"/> and
/// the last slot that still ends by <see cref="ClosesAt"/>. Hours are evaluated in
/// the office time zone; tours are stored in UTC.
/// </summary>
public class BusinessHours
{
    public static readonly TimeSpan TourLength = TimeSpan.FromHours(1);

    public BusinessHours(TimeZoneInfo timeZone, TimeOnly opensAt, TimeOnly closesAt)
    {
        if (closesAt <= opensAt)
        {
            throw new ArgumentException("Closing time must be after opening time.", nameof(closesAt));
        }

        TimeZone = timeZone;
        OpensAt = opensAt;
        ClosesAt = closesAt;
    }

    /// <summary>9:00 AM to 6:00 PM in the given time zone.</summary>
    public static BusinessHours Default(TimeZoneInfo timeZone) =>
        new(timeZone, new TimeOnly(9, 0), new TimeOnly(18, 0));

    public TimeZoneInfo TimeZone { get; }

    public TimeOnly OpensAt { get; }

    public TimeOnly ClosesAt { get; }

    /// <summary>Throws a <see cref="DomainException"/> if a tour cannot start at <paramref name="startUtc"/>.</summary>
    public void EnsureBookable(DateTime startUtc, DateTime nowUtc)
    {
        EnsureUtc(startUtc, nameof(startUtc));
        EnsureUtc(nowUtc, nameof(nowUtc));

        if (startUtc <= nowUtc)
        {
            throw new DomainException(TourErrors.InPast, "Tours can only be scheduled in the future.");
        }

        if (startUtc.Minute != 0 || startUtc.Second != 0 || startUtc.Millisecond != 0)
        {
            throw new DomainException(TourErrors.NotOnTheHour, "Tours must start on the hour.");
        }

        var localStart = TimeOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(startUtc, TimeZone));
        if (!IsWithinHours(localStart))
        {
            throw new DomainException(
                TourErrors.OutsideBusinessHours,
                $"Tours must start and end between {OpensAt:HH\\:mm} and {ClosesAt:HH\\:mm}.");
        }
    }

    /// <summary>All slot start times (UTC) for a local calendar day, regardless of bookings.</summary>
    public IReadOnlyList<DateTime> SlotsFor(DateOnly localDate)
    {
        var count = (int)((ClosesAt - OpensAt) / TourLength);
        return Enumerable.Range(0, count)
            .Select(i => localDate.ToDateTime(OpensAt).Add(TourLength * i))
            .Select(local => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), TimeZone))
            .ToList();
    }

    private bool IsWithinHours(TimeOnly localStart) =>
        localStart >= OpensAt && localStart.ToTimeSpan() + TourLength <= ClosesAt.ToTimeSpan();

    private static void EnsureUtc(DateTime value, string name)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Value must be UTC.", name);
        }
    }
}
