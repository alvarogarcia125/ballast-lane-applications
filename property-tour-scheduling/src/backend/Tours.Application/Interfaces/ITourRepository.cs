using Tours.Domain.Tours;

namespace Tours.Application.Interfaces;

public interface ITourRepository
{
    /// <summary>Returns the tour only if it belongs to the agent (with Property and Prospect loaded).</summary>
    Task<Tour?> GetForAgentAsync(int tourId, int agentId, CancellationToken ct);

    /// <summary>The agent's tours ordered by ScheduledAt, optionally filtered by status.</summary>
    Task<IReadOnlyList<Tour>> ListForAgentAsync(int agentId, TourStatus? status, CancellationToken ct);

    /// <summary>True if a non-cancelled tour already holds that property at that start time.</summary>
    Task<bool> IsSlotTakenAsync(int propertyId, DateTime startUtc, int? excludingTourId, CancellationToken ct);

    /// <summary>Start times of non-cancelled tours for a property in [fromUtc, toUtc).</summary>
    Task<IReadOnlyCollection<DateTime>> GetBookedStartsAsync(int propertyId, DateTime fromUtc, DateTime toUtc, CancellationToken ct);

    void Add(Tour tour);

    void Remove(Tour tour);
}
