using System.Globalization;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace TaskManagement.Api.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The owner id always comes from the validated token, never from the request.</summary>
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);
        var sub = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return int.TryParse(sub, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : throw new InvalidOperationException("Authenticated principal has no numeric 'sub' claim.");
    }
}
