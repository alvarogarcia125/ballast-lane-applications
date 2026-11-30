using System.ComponentModel.DataAnnotations;

namespace Tours.Infrastructure.Security;

/// <summary>Shared by Identity.Api (issues tokens) and Tours.Api (validates them).</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>HMAC-SHA256 key, at least 32 characters. Comes from user secrets or environment variables, never from source.</summary>
    [Required]
    [MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int ExpiresMinutes { get; set; } = 60;
}
