using System.Net.Mail;

namespace Tours.Domain.Helpers;

public static class EmailAddress
{
    public const int MaxLength = 256;

    /// <summary>Trims and lower-cases an email, or throws if it is not valid.</summary>
    public static string Normalize(string? email, string errorCode)
    {
        var value = email?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(value) || value.Length > MaxLength || !MailAddress.TryCreate(value, out var parsed) || parsed.Address != value)
        {
            throw new DomainException(errorCode, "A valid email address is required.");
        }

        return value;
    }
}
