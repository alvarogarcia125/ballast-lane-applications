using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tours.Application.DTOs;
using Tours.Domain.Users;
using Tours.Infrastructure;

namespace Identity.Api.Tests;

public sealed class AuthEndpointsTests : IDisposable
{
    private readonly IdentityApiFactory _factory = new();
    private readonly HttpClient _client;

    public AuthEndpointsTests() => _client = _factory.CreateClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static object Registration(string email = "ana@x.com", string password = "Passw0rd!") =>
        new { email, password, fullName = "Ana Agent" };

    [Fact]
    public async Task Register_Returns201WithToken_AndStoresAHashNotThePassword()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", Registration());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body!.AccessToken));
        Assert.Equal("ana@x.com", body.User.Email);

        await using var scope = _factory.Services.CreateAsyncScope();
        var stored = await scope.ServiceProvider.GetRequiredService<ToursDbContext>().Users.SingleAsync();
        Assert.DoesNotContain("Passw0rd!", stored.Password);
        Assert.StartsWith("PBKDF2-SHA256$", stored.Password);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        await _client.PostAsJsonAsync("/api/auth/register", Registration());

        var response = await _client.PostAsJsonAsync("/api/auth/register", Registration(email: "ANA@x.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(UserErrors.EmailTaken, (await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Register_WeakPassword_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", Registration(password: "abcdefgh"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("validation_failed", body);
        Assert.Contains("Password", body);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenThatWorksOnMe()
    {
        await _client.PostAsJsonAsync("/api/auth/register", Registration());

        var login = await _client.PostAsJsonAsync("/api/auth/login", new { email = "ana@x.com", password = "Passw0rd!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var auth = await login.Content.ReadFromJsonAsync<AuthResponse>();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        var me = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var user = await me.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal(auth.User, user);
    }

    [Theory]
    [InlineData("ana@x.com", "WrongPass1")]
    [InlineData("ghost@x.com", "Passw0rd!")]
    public async Task Login_BadCredentials_Returns401(string email, string password)
    {
        await _client.PostAsJsonAsync("/api/auth/register", Registration());

        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email, password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains(UserErrors.InvalidCredentials, (await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Me_WithoutToken_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/auth/me")).StatusCode);
    }
}
