using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace TaskManagement.Api.IntegrationTests;

public class AuthenticationTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AuthenticationTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private static string CreateToken(string signingKey, DateTime expires, string issuer = ApiFactory.Issuer)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = ApiFactory.Audience,
            NotBefore = expires.AddHours(-2),
            IssuedAt = expires.AddHours(-2),
            Expires = expires,
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, "1")]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private async Task<HttpStatusCode> GetTasksWithTokenAsync(string? token)
    {
        using var client = _factory.CreateClient();
        if (token is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        using var response = await client.GetAsync(new Uri("/api/tasks", UriKind.Relative));
        return response.StatusCode;
    }

    [Fact]
    public async Task Health_IsPublic()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/health", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Tasks_WithoutToken_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, await GetTasksWithTokenAsync(null));
    }

    [Fact]
    public async Task Tasks_ExpiredToken_Returns401()
    {
        var token = CreateToken(ApiFactory.SigningKey, DateTime.UtcNow.AddMinutes(-5));

        Assert.Equal(HttpStatusCode.Unauthorized, await GetTasksWithTokenAsync(token));
    }

    [Fact]
    public async Task Tasks_TokenSignedWithAnotherKey_Returns401()
    {
        var token = CreateToken("a-completely-different-signing-key-987654", DateTime.UtcNow.AddMinutes(30));

        Assert.Equal(HttpStatusCode.Unauthorized, await GetTasksWithTokenAsync(token));
    }

    [Fact]
    public async Task Tasks_TokenFromAnotherIssuer_Returns401()
    {
        var token = CreateToken(ApiFactory.SigningKey, DateTime.UtcNow.AddMinutes(30), issuer: "someone-else");

        Assert.Equal(HttpStatusCode.Unauthorized, await GetTasksWithTokenAsync(token));
    }
}
