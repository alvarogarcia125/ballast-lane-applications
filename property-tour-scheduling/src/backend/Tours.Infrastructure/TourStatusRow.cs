using Tours.Domain.Tours;

namespace Tours.Infrastructure;

/// <summary>Row of the TourStatuses lookup table. Ids mirror <see cref="TourStatus"/>.</summary>
public sealed class TourStatusRow
{
    public TourStatus Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsFinal { get; set; }
}
