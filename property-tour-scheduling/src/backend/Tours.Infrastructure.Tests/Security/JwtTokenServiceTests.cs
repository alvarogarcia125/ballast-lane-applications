using Microsoft.Extensions.Time.Testing;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Domain.Users;
using Tours.Infrastructure.Security;

namespace Tours.Infrastructure.Tests.Security;

public class JwtTokenServiceTests
{
    private static readonly JwtOptions Options = new()
    {
        Issuer = "identity-api",
        Audience = "tours-api",
        SigningKey = "test-signing-key-that-is-long-enough-123",
        ExpiresMinutes = 30,
    };

    [Fact]
    public async Task Issue_CreatesAValidSignedTokenWithUserClaims()
    {
        var now = DateTime.UtcNow;
        var clock = new FakeTimeProvider(new DateTimeOffset(now));
        var sut = new JwtTokenService(Microsoft.Extensions.Options.Options.Create(Options), clock);
        var user = new User("ana@x.com", "hash", "Ana Agent", now);

        var token = sut.Issue(user);

        Assert.Equal(now.AddMinutes(30), token.ExpiresAt);
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, new TokenValidationParameters
        {
            ValidIssuer = Options.Issuer,
            ValidAudience = Options.Audience,
            IssuerSigningKey = JwtTokenService.CreateKey(Options.SigningKey),
        });

        Assert.True(result.IsValid);
        Assert.Equal("0", result.Claims[JwtRegisteredClaimNames.Sub]);
        Assert.Equal("ana@x.com", result.Claims[JwtRegisteredClaimNames.Email]);
    }
}
