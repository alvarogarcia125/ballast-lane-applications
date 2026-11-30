namespace Tours.Domain.Tours;

/// <summary>
/// Tour lifecycle. Values match the seeded rows of the TourStatuses lookup table.
/// </summary>
public enum TourStatus : byte
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3,
}

public static class TourStatusExtensions
{
    /// <summary>Final statuses lock the tour: no further edits or transitions.</summary>
    public static bool IsFinal(this TourStatus status) =>
        status is TourStatus.Completed or TourStatus.Cancelled;
}
