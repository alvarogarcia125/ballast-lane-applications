using Microsoft.EntityFrameworkCore;
using Tours.Application.Interfaces;
using Tours.Domain.Properties;

namespace Tours.Infrastructure.Repositories;

internal sealed class PropertyRepository(ToursDbContext db) : IPropertyRepository
{
    public Task<Property?> GetAsync(int id, CancellationToken ct) =>
        db.Properties.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Property>> ListActiveAsync(CancellationToken ct) =>
        await db.Properties.AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(ct);
}
