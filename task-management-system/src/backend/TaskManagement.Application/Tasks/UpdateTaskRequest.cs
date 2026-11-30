namespace TaskManagement.Application.Tasks;

public record UpdateTaskRequest(string Title, string? Description, string Status, DateOnly? DueDate, string RowVersion);
