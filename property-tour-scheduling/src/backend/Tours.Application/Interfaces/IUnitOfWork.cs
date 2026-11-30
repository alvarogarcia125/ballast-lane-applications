namespace Tours.Application.Interfaces;

public interface IUnitOfWork
{
    /// <summary>Persists changes. Throws <see cref="Exceptions.ConflictException"/> when a unique rule is hit.</summary>
    Task SaveChangesAsync(CancellationToken ct);
}
