using Tours.Application.Interfaces;
using FluentValidation;
using Tours.Application.Exceptions;
using Tours.Application.DTOs;
using Tours.Domain.Helpers;
using Tours.Domain.Properties;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;

namespace Tours.Application.Services;

/// <summary>Agent-facing tour use cases. Every call is scoped to the calling agent.</summary>
public sealed class TourService(
    ITourRepository tours,
    IPropertyRepository properties,
    IProspectRepository prospects,
    IUnitOfWork unitOfWork,
    BusinessHours hours,
    TimeProvider timeProvider,
    IValidator<TourRequest> requestValidator,
    IValidator<ChangeStatusRequest> statusValidator)
{
    public async Task<IReadOnlyList<TourDto>> ListAsync(int agentId, TourStatus? status, CancellationToken ct)
    {
        var list = await tours.ListForAgentAsync(agentId, status, ct);
        return list.Select(TourDto.From).ToList();
    }

    public async Task<TourDto> GetAsync(int agentId, int tourId, CancellationToken ct) =>
        TourDto.From(await LoadOwnAsync(agentId, tourId, ct));

    public async Task<TourDto> ScheduleAsync(int agentId, TourRequest request, CancellationToken ct)
    {
        await requestValidator.ValidateAndThrowAsync(request, ct);
        var startUtc = ToUtc(request.ScheduledAt);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var property = await LoadPropertyAsync(request.PropertyId, ct);
        var prospect = await ResolveProspectAsync(agentId, request, now, ct);

        var tour = new Tour(agentId, property, prospect, startUtc, request.Notes, hours, now);
        await EnsureSlotFreeAsync(property.Id, startUtc, excludingTourId: null, ct);

        tours.Add(tour);
        await unitOfWork.SaveChangesAsync(ct);
        return TourDto.From(tour);
    }

    public async Task<TourDto> UpdateAsync(int agentId, int tourId, TourRequest request, CancellationToken ct)
    {
        await requestValidator.ValidateAndThrowAsync(request, ct);
        var startUtc = ToUtc(request.ScheduledAt);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var tour = await LoadOwnAsync(agentId, tourId, ct);
        var property = await LoadPropertyAsync(request.PropertyId, ct);
        var prospect = await ResolveProspectAsync(agentId, request, now, ct);

        tour.Reschedule(property, prospect, startUtc, request.Notes, hours, now);
        await EnsureSlotFreeAsync(property.Id, startUtc, tour.Id, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return TourDto.From(tour);
    }

    public async Task<TourDto> ChangeStatusAsync(int agentId, int tourId, ChangeStatusRequest request, CancellationToken ct)
    {
        await statusValidator.ValidateAndThrowAsync(request, ct);

        var tour = await LoadOwnAsync(agentId, tourId, ct);
        tour.MoveTo(request.Status!.Value, timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(ct);
        return TourDto.From(tour);
    }

    public async Task DeleteAsync(int agentId, int tourId, CancellationToken ct)
    {
        var tour = await LoadOwnAsync(agentId, tourId, ct);
        tours.Remove(tour);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Tour> LoadOwnAsync(int agentId, int tourId, CancellationToken ct) =>
        await tours.GetForAgentAsync(tourId, agentId, ct)
        ?? throw new NotFoundException(TourErrors.NotFound, $"Tour {tourId} was not found.");

    private async Task<Property> LoadPropertyAsync(int propertyId, CancellationToken ct) =>
        await properties.GetAsync(propertyId, ct)
        ?? throw new NotFoundException(PropertyErrors.NotFound, $"Property {propertyId} was not found.");

    private async Task<Prospect> ResolveProspectAsync(int agentId, TourRequest request, DateTime now, CancellationToken ct)
    {
        var email = EmailAddress.Normalize(request.ProspectEmail, ProspectErrors.Invalid);
        var existing = await prospects.FindByEmailAsync(agentId, email, ct);
        if (existing is not null)
        {
            existing.UpdateContact(request.ProspectName, request.ProspectPhone);
            return existing;
        }

        var prospect = new Prospect(agentId, request.ProspectName, email, request.ProspectPhone, now);
        prospects.Add(prospect);
        return prospect;
    }

    private async Task EnsureSlotFreeAsync(int propertyId, DateTime startUtc, int? excludingTourId, CancellationToken ct)
    {
        if (await tours.IsSlotTakenAsync(propertyId, startUtc, excludingTourId, ct))
        {
            throw new ConflictException(TourErrors.SlotTaken, "This property already has a tour at that time.");
        }
    }

    // The validator guarantees a value; the guard only protects against misuse.
    private static DateTime ToUtc(DateTimeOffset? value) =>
        value?.UtcDateTime ?? throw new ArgumentException("ScheduledAt is required.", nameof(value));
}
