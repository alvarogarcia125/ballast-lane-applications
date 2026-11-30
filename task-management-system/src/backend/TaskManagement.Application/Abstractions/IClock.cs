namespace TaskManagement.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }

    DateOnly TodayUtc => DateOnly.FromDateTime(UtcNow);
}
