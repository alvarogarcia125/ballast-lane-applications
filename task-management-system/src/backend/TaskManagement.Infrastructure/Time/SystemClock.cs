using TaskManagement.Application.Abstractions;

namespace TaskManagement.Infrastructure.Time;

public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
