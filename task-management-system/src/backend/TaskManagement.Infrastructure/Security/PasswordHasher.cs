using Microsoft.AspNetCore.Identity;
using TaskManagement.Domain.Users;

namespace TaskManagement.Infrastructure.Security;

/// <summary>Wraps ASP.NET Core Identity's PBKDF2 hasher.</summary>
public class PasswordHasher : Application.Abstractions.IPasswordHasher
{
    private readonly PasswordHasher<User> _inner = new();

    public string Hash(string password) => _inner.HashPassword(null!, password);

    public bool Verify(string passwordHash, string providedPassword) =>
        _inner.VerifyHashedPassword(null!, passwordHash, providedPassword) != PasswordVerificationResult.Failed;
}
