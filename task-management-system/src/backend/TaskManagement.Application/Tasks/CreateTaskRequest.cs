namespace TaskManagement.Application.Tasks;

public record CreateTaskRequest(string Title, string? Description, DateOnly? DueDate);
