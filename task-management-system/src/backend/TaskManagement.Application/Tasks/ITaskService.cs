namespace TaskManagement.Application.Tasks;

public interface ITaskService
{
    Task<PagedResult<TaskResponse>> ListAsync(int userId, ListTasksRequest request, CancellationToken cancellationToken);

    Task<TaskResponse> GetAsync(int userId, int id, CancellationToken cancellationToken);

    Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request, CancellationToken cancellationToken);

    Task<TaskResponse> UpdateAsync(int userId, int id, UpdateTaskRequest request, CancellationToken cancellationToken);

    Task<TaskResponse> ChangeStatusAsync(int userId, int id, ChangeTaskStatusRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(int userId, int id, CancellationToken cancellationToken);
}
