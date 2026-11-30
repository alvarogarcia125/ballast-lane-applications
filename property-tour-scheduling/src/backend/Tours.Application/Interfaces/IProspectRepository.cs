using Tours.Domain.Prospects;

namespace Tours.Application.Interfaces;

public interface IProspectRepository
{
    Task<Prospect?> FindByEmailAsync(int agentId, string email, CancellationToken ct);

    void Add(Prospect prospect);
}
