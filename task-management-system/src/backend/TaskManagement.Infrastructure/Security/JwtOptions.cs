namespace TaskManagement.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public const int MinimumSigningKeyBytes = 32;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    /// <summary>Comes from user-secrets or environment variables, never appsettings.json.</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int LifetimeMinutes { get; set; } = 60;
}
