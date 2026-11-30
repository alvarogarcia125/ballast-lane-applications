namespace Tours.Application.DTOs;

/// <summary>Body for creating or editing a tour. The prospect is found by email (per agent) or created inline.</summary>
public sealed record TourRequest
{
    public int PropertyId { get; init; }

    public string ProspectName { get; init; } = string.Empty;

    public string ProspectEmail { get; init; } = string.Empty;

    public string? ProspectPhone { get; init; }

    /// <summary>Start time with an offset (e.g. 2030-01-08T10:00:00-05:00 or ...Z).</summary>
    public DateTimeOffset? ScheduledAt { get; init; }

    public string? Notes { get; init; }
}
