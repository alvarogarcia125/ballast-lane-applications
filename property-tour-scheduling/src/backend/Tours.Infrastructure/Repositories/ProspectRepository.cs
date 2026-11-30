using Microsoft.EntityFrameworkCore;
using Tours.Application.Interfaces;
using Tours.Domain.Prospects;

namespace Tours.Infrastructure.Repositories;

internal sealed class ProspectRepository(ToursDbContext db) : IProspectRepository
{
    public Task<Prospect?> FindByEmailAsync(int agentId, string email, CancellationToken ct) =>
        db.Prospects.FirstOrDefaultAsync(p => p.AgentId == agentId && p.Email == email, ct);

    public void Add(Prospect prospect) => db.Prospects.Add(prospect);
}
