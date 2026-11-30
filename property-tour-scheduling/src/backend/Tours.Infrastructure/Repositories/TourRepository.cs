using Microsoft.EntityFrameworkCore;
using Tours.Application.Interfaces;
using Tours.Domain.Tours;

namespace Tours.Infrastructure.Repositories;

internal sealed class TourRepository(ToursDbContext db) : ITourRepository
{
    public Task<Tour?> GetForAgentAsync(int tourId, int agentId, CancellationToken ct) =>
        WithDetails().FirstOrDefaultAsync(t => t.Id == tourId && t.AgentId == agentId, ct);

    public async Task<IReadOnlyList<Tour>> ListForAgentAsync(int agentId, TourStatus? status, CancellationToken ct)
    {
        var query = WithDetails().AsNoTracking().Where(t => t.AgentId == agentId);
        if (status is not null)
        {
            query = query.Where(t => t.Status == status);
        }

        return await query.OrderBy(t => t.ScheduledAt).ThenBy(t => t.Id).ToListAsync(ct);
    }

    public Task<bool> IsSlotTakenAsync(int propertyId, DateTime startUtc, int? excludingTourId, CancellationToken ct) =>
        db.Tours.AnyAsync(
            t => t.PropertyId == propertyId
                 && t.ScheduledAt == startUtc
                 && t.Status != TourStatus.Cancelled
                 && (excludingTourId == null || t.Id != excludingTourId),
            ct);

    public async Task<IReadOnlyCollection<DateTime>> GetBookedStartsAsync(int propertyId, DateTime fromUtc, DateTime toUtc, CancellationToken ct)
    {
        var starts = await db.Tours.AsNoTracking()
            .Where(t => t.PropertyId == propertyId
                        && t.Status != TourStatus.Cancelled
                        && t.ScheduledAt >= fromUtc
                        && t.ScheduledAt < toUtc)
            .Select(t => t.ScheduledAt)
            .ToListAsync(ct)
            ;

        return starts.ToHashSet();
    }

    public void Add(Tour tour) => db.Tours.Add(tour);

    public void Remove(Tour tour) => db.Tours.Remove(tour);

    private IQueryable<Tour> WithDetails() => db.Tours.Include(t => t.Property).Include(t => t.Prospect);
}
