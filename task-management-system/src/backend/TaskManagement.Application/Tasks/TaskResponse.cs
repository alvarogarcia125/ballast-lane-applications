namespace TaskManagement.Application.Tasks;

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    string Status,
    DateOnly? DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string RowVersion);
