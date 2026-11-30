namespace TaskManagement.Application.Tasks;

public record ListTasksRequest(string? Status, DateOnly? DueBefore, int Page = 1, int PageSize = 20);
