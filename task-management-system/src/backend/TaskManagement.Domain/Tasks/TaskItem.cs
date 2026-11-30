using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Tasks;

/// <summary>A task owned by a single user. Named TaskItem to avoid clashing with System.Threading.Tasks.Task.</summary>
public class TaskItem
{
    public TaskItem(int userId, string title, string? description, DateOnly? dueDate, DateOnly today, DateTime nowUtc)
    {
        if (userId <= 0)
        {
            throw new DomainException("A task must belong to a user.");
        }

        EnsureDueDateNotInPast(dueDate, today);

        UserId = userId;
        Title = NormalizeTitle(title);
        Description = NormalizeDescription(description);
        DueDate = dueDate;
        Status = TaskItemStatus.Pending;
        CreatedAt = nowUtc;
        UpdatedAt = nowUtc;
    }

    // Required by EF Core to materialize rows.
    protected TaskItem()
    {
    }

    public int Id { get; private set; }

    public int UserId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TaskItemStatus Status { get; private set; }

    public DateOnly? DueDate { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public bool IsOwnedBy(int userId) => UserId == userId;

    public void Update(string title, string? description, DateOnly? dueDate, TaskItemStatus status, DateOnly today, DateTime nowUtc)
    {
        // A past due date that is left unchanged is allowed, so overdue tasks can still be edited.
        if (dueDate != DueDate)
        {
            EnsureDueDateNotInPast(dueDate, today);
        }

        EnsureValidStatus(status);

        Title = NormalizeTitle(title);
        Description = NormalizeDescription(description);
        DueDate = dueDate;
        Status = status;
        UpdatedAt = nowUtc;
    }

    public void ChangeStatus(TaskItemStatus status, DateTime nowUtc)
    {
        EnsureValidStatus(status);
        Status = status;
        UpdatedAt = nowUtc;
    }

    private static string NormalizeTitle(string title)
    {
        var trimmed = title?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            throw new DomainException("Title is required.");
        }

        if (trimmed.Length > TaskItemRules.TitleMaxLength)
        {
            throw new DomainException($"Title cannot exceed {TaskItemRules.TitleMaxLength} characters.");
        }

        return trimmed;
    }

    private static string? NormalizeDescription(string? description)
    {
        var trimmed = description?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        if (trimmed.Length > TaskItemRules.DescriptionMaxLength)
        {
            throw new DomainException($"Description cannot exceed {TaskItemRules.DescriptionMaxLength} characters.");
        }

        return trimmed;
    }

    private static void EnsureDueDateNotInPast(DateOnly? dueDate, DateOnly today)
    {
        if (dueDate.HasValue && dueDate.Value < today)
        {
            throw new DomainException("Due date cannot be in the past.");
        }
    }

    private static void EnsureValidStatus(TaskItemStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new DomainException("Status is not valid.");
        }
    }
}
