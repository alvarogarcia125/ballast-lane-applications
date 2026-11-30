using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

public record TaskQuery(TaskItemStatus? Status, DateOnly? DueBefore, int Page, int PageSize);
