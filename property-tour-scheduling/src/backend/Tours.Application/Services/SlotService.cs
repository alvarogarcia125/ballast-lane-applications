using Tours.Application.Interfaces;
using Tours.Application.Exceptions;
using Tours.Application.DTOs;
using Tours.Domain.Properties;
using Tours.Domain.Tours;

namespace Tours.Application.Services;

/// <summary>Public availability: which hourly slots of a day are still open for a property.</summary>
public sealed class SlotService(
    ITourRepository tours,
    IPropertyRepository properties,
    BusinessHours hours,
    TimeProvider timeProvider)
{
    public async Task<PropertySlotsDto> GetAsync(int propertyId, DateOnly localDate, CancellationToken ct)
    {
        var property = await properties.GetAsync(propertyId, ct);
        if (property is null || !property.IsActive)
        {
            throw new NotFoundException(PropertyErrors.NotFound, $"Property {propertyId} was not found.");
        }

        var starts = hours.SlotsFor(localDate);
        var booked = await tours
            .GetBookedStartsAsync(propertyId, starts[0], starts[^1].Add(BusinessHours.TourLength), ct)
            ;
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var slots = starts
            .Select(start => new SlotDto(start, start.Add(BusinessHours.TourLength), start > now && !booked.Contains(start)))
            .ToList();

        return new PropertySlotsDto(propertyId, localDate, hours.TimeZone.Id, slots);
    }
}
