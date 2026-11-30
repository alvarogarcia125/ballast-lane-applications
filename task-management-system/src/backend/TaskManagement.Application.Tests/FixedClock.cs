using TaskManagement.Application.Abstractions;

namespace TaskManagement.Application.Tests;

internal sealed class FixedClock : IClock
{
    public FixedClock(DateTime utcNow)
    {
        UtcNow = utcNow;
    }

    public DateTime UtcNow { get; }

    public DateOnly TodayUtc => DateOnly.FromDateTime(UtcNow);
}
