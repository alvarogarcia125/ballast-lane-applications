using Tours.Domain.Helpers;

namespace Tours.Domain.Users;

/// <summary>A leasing agent account. <see cref="Password"/> holds a PBKDF2 hash, never plain text.</summary>
public class User
{
    public const int FullNameMaxLength = 150;

    private User()
    {
    }

    public int Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    /// <summary>The PBKDF2 hash of the password (never plain text).</summary>
    public string Password { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    /// <summary>Creates an agent account. Expects an already hashed password.</summary>
    public User(string? email, string passwordHash, string? fullName, DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("A password hash is required.", nameof(passwordHash));
        }

        Email = EmailAddress.Normalize(email, UserErrors.Invalid);
        Password = passwordHash;
        FullName = TextValidations.Required(fullName, FullNameMaxLength, UserErrors.Invalid, "Full name");
        CreatedAt = nowUtc;
    }
}
