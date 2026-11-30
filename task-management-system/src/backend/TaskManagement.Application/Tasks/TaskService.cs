using FluentValidation;
using TaskManagement.Application.Abstractions;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly IClock _clock;
    private readonly IValidator<CreateTaskRequest> _createValidator;
    private readonly IValidator<UpdateTaskRequest> _updateValidator;
    private readonly IValidator<ChangeTaskStatusRequest> _statusValidator;
    private readonly IValidator<ListTasksRequest> _listValidator;

    public TaskService(
        ITaskRepository tasks,
        IClock clock,
        IValidator<CreateTaskRequest> createValidator,
        IValidator<UpdateTaskRequest> updateValidator,
        IValidator<ChangeTaskStatusRequest> statusValidator,
        IValidator<ListTasksRequest> listValidator)
    {
        _tasks = tasks;
        _clock = clock;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _statusValidator = statusValidator;
        _listValidator = listValidator;
    }

    public async Task<PagedResult<TaskResponse>> ListAsync(int userId, ListTasksRequest request, CancellationToken cancellationToken)
    {
        await _listValidator.ValidateAndThrowAsync(request, cancellationToken);

        TaskItemStatus? status = null;
        if (TaskStatusParser.TryParse(request.Status, out var parsed))
        {
            status = parsed;
        }

        var query = new TaskQuery(status, request.DueBefore, request.Page, request.PageSize);
        var page = await _tasks.ListForUserAsync(userId, query, cancellationToken);
        return new PagedResult<TaskResponse>(
            page.Items.Select(t => t.ToResponse()).ToList(), page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<TaskResponse> GetAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var task = await LoadOwnedAsync(userId, id, cancellationToken);
        return task.ToResponse();
    }

    public async Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var task = new TaskItem(userId, request.Title, request.Description, request.DueDate, _clock.TodayUtc, _clock.UtcNow);
        _tasks.Add(task);
        await _tasks.SaveChangesAsync(cancellationToken);
        return task.ToResponse();
    }

    public async Task<TaskResponse> UpdateAsync(int userId, int id, UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var task = await LoadOwnedAsync(userId, id, cancellationToken);
        var status = TaskStatusParser.Parse(request.Status);

        _tasks.SetExpectedRowVersion(task, Convert.FromBase64String(request.RowVersion));
        task.Update(request.Title, request.Description, request.DueDate, status, _clock.TodayUtc, _clock.UtcNow);
        await _tasks.SaveChangesAsync(cancellationToken);
        return task.ToResponse();
    }

    public async Task<TaskResponse> ChangeStatusAsync(int userId, int id, ChangeTaskStatusRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _statusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var task = await LoadOwnedAsync(userId, id, cancellationToken);
        var status = TaskStatusParser.Parse(request.Status);
        task.ChangeStatus(status, _clock.UtcNow);
        await _tasks.SaveChangesAsync(cancellationToken);
        return task.ToResponse();
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var task = await LoadOwnedAsync(userId, id, cancellationToken);
        _tasks.Remove(task);
        await _tasks.SaveChangesAsync(cancellationToken);
    }

    // Another user's task is reported exactly like a missing one, so ids cannot be probed.
    private async Task<TaskItem> LoadOwnedAsync(int userId, int id, CancellationToken cancellationToken) =>
        await _tasks.GetForUserAsync(id, userId, cancellationToken)
        ?? throw new NotFoundException($"Task {id} was not found.");
}
