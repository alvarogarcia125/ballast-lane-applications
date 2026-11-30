using Tours.Domain.Properties;

namespace Tours.Application.Interfaces;

public interface IPropertyRepository
{
    Task<Property?> GetAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<Property>> ListActiveAsync(CancellationToken ct);
}
