using Tours.Domain.Tours;

namespace Tours.Application.DTOs;

public sealed record TourDto(
    int Id,
    int PropertyId,
    string PropertyName,
    string PropertyAddress,
    int ProspectId,
    string ProspectName,
    string ProspectEmail,
    string? ProspectPhone,
    TourStatus Status,
    bool IsFinal,
    DateTime ScheduledAt,
    DateTime EndsAt,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static TourDto From(Tour tour)
    {
        var property = tour.Property ?? throw new InvalidOperationException("Tour.Property must be loaded.");
        var prospect = tour.Prospect ?? throw new InvalidOperationException("Tour.Prospect must be loaded.");

        return new TourDto(
            tour.Id,
            property.Id,
            property.Name,
            property.Address,
            prospect.Id,
            prospect.FullName,
            prospect.Email,
            prospect.Phone,
            tour.Status,
            tour.Status.IsFinal(),
            tour.ScheduledAt,
            tour.ScheduledAt.Add(BusinessHours.TourLength),
            tour.Notes,
            tour.CreatedAt,
            tour.UpdatedAt);
    }
}
