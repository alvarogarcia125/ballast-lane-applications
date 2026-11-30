using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions;
using TaskManagement.Application.Common;
using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskManagementDbContext _db;

    public TaskRepository(TaskManagementDbContext db)
    {
        _db = db;
    }

    public Task<TaskItem?> GetForUserAsync(int id, int userId, CancellationToken cancellationToken) =>
        _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);

    public async Task<PagedResult<TaskItem>> ListForUserAsync(int userId, TaskQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var tasks = _db.Tasks.AsNoTracking().Where(t => t.UserId == userId);
        if (query.Status.HasValue)
        {
            tasks = tasks.Where(t => t.Status == query.Status.Value);
        }

        if (query.DueBefore.HasValue)
        {
            tasks = tasks.Where(t => t.DueDate != null && t.DueDate < query.DueBefore.Value);
        }

        var total = await tasks.CountAsync(cancellationToken);

        // Tasks without a due date go last; Id keeps paging stable.
        var items = await tasks
            .OrderBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenBy(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskItem>(items, query.Page, query.PageSize, total);
    }

    public void Add(TaskItem task) => _db.Tasks.Add(task);

    public void Remove(TaskItem task) => _db.Tasks.Remove(task);

    public void SetExpectedRowVersion(TaskItem task, byte[] rowVersion) =>
        _db.Entry(task).Property(t => t.RowVersion).OriginalValue = rowVersion;

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException("The task was changed by someone else. Reload it and try again.", ex);
        }
    }
}
