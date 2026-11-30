using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

public static class TaskMapping
{
    public static TaskResponse ToResponse(this TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return new TaskResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Status.ToString(),
            task.DueDate,
            task.CreatedAt,
            task.UpdatedAt,
            Convert.ToBase64String(task.RowVersion));
    }
}
