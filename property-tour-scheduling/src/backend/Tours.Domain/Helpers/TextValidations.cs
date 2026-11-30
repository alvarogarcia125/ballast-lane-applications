namespace Tours.Domain.Helpers;

/// <summary>
/// Invariant checks for entities. These protect the domain no matter who calls it; request
/// validation (FluentValidation, Application layer) runs earlier and gives friendlier field errors.
/// </summary>
public static class TextValidations
{
    /// <summary>Trims <paramref name="value"/> and throws if it is empty or longer than <paramref name="maxLength"/>.</summary>
    public static string Required(string? value, int maxLength, string errorCode, string field)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw new DomainException(errorCode, $"{field} is required.");
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainException(errorCode, $"{field} cannot exceed {maxLength} characters.");
        }

        return trimmed;
    }

    /// <summary>Trims an optional value; returns null when blank and throws if it is too long.</summary>
    public static string? Optional(string? value, int maxLength, string errorCode, string field)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return trimmed.Length <= maxLength
            ? trimmed
            : throw new DomainException(errorCode, $"{field} cannot exceed {maxLength} characters.");
    }
}
