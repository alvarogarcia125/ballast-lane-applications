using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

/// <summary>Accepts status names only ("Pending", "InProgress", "Done", any case). Numbers are rejected.</summary>
public static class TaskStatusParser
{
    public static bool TryParse(string? value, out TaskItemStatus status)
    {
        status = default;
        if (string.IsNullOrWhiteSpace(value) || value.Trim().All(char.IsAsciiDigit) || value.Contains(',', StringComparison.Ordinal))
        {
            return false;
        }

        return Enum.TryParse(value.Trim(), ignoreCase: true, out status) && Enum.IsDefined(status);
    }

    /// <summary>Parses a value that a validator has already accepted.</summary>
    public static TaskItemStatus Parse(string value) =>
        TryParse(value, out var status) ? status : throw new ArgumentException("Status is not valid.", nameof(value));
}
