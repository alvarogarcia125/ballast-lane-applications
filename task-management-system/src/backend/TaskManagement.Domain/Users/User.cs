using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Users;

public class User
{
    public User(string email, string passwordHash, string fullName, DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("Password hash is required.");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("Full name is required.");
        }

        Email = NormalizeEmail(email);
        Password = passwordHash;
        FullName = fullName.Trim();
        CreatedAt = nowUtc;
    }

    // Required by EF Core to materialize rows.
    protected User()
    {
    }

    public int Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    /// <summary>Stores the password hash, never the plain-text password.</summary>
    public string Password { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    public static string NormalizeEmail(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        return email.Trim().ToLowerInvariant();
    }
}
