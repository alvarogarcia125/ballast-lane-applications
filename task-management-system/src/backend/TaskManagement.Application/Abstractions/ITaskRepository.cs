using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Abstractions;

public interface ITaskRepository
{
    /// <summary>Returns the task only when it belongs to <paramref name="userId"/>; otherwise null.</summary>
    Task<TaskItem?> GetForUserAsync(int id, int userId, CancellationToken cancellationToken);

    Task<PagedResult<TaskItem>> ListForUserAsync(int userId, TaskQuery query, CancellationToken cancellationToken);

    void Add(TaskItem task);

    void Remove(TaskItem task);

    /// <summary>Sets the row version the client last saw, so a stale update is detected on save.</summary>
    void SetExpectedRowVersion(TaskItem task, byte[] rowVersion);

    /// <exception cref="Common.ConcurrencyConflictException">The row changed since it was read.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
