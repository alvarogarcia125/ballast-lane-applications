using Microsoft.Extensions.Time.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Domain.Users;
using Tours.Infrastructure;
using Tours.Infrastructure.Security;

namespace Tours.Api.IntegrationTests;

/// <summary>
/// Hosts the real Tours.Api in memory on SQLite. Business time is pinned to <see cref="Now"/>
/// (Mon 2030-01-07 08:00 Bogota); tokens are signed with the test key and real time.
/// </summary>
public sealed class ToursApiFactory : WebApplicationFactory<Program>
{
    public const string SigningKey = "integration-tests-signing-key-0123456789";
    public static readonly DateTime Now = new(2030, 1, 7, 13, 0, 0, DateTimeKind.Utc);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public ToursApiFactory() => _connection.Open();

    /// <summary>2030-01-08 at the given Bogota hour, with offset, as the UI sends it.</summary>
    public static DateTimeOffset TomorrowAt(int localHour) => new(2030, 1, 8, localHour, 0, 0, TimeSpan.FromHours(-5));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Same DI checks as Development, so a missing registration fails the tests, not the demo.
        builder.UseDefaultServiceProvider(o =>
        {
            o.ValidateOnBuild = true;
            o.ValidateScopes = true;
        });
        builder.UseSetting("ConnectionStrings:ToursDb", "unused");
        builder.UseSetting("Jwt:Issuer", "identity-api");
        builder.UseSetting("Jwt:Audience", "tours-api");
        builder.UseSetting("Jwt:SigningKey", SigningKey);
        builder.UseSetting("Seed:ApplyMigrations", "false");
        builder.UseSetting("Seed:DemoData", "false");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ToursDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ToursDbContext>>();
            services.AddDbContext<ToursDbContext>(o => o.UseSqlite(_connection));

            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(new FakeTimeProvider(new DateTimeOffset(Now)));
        });
    }

    protected override void ConfigureClient(HttpClient client)
    {
        base.ConfigureClient(client);
        EnsureDatabase();
    }

    /// <summary>Creates an agent straight in the database and returns a bearer token for it.</summary>
    public async Task<(User Agent, string Token)> CreateAgentAsync(string email)
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ToursDbContext>();
        var agent = new User(email, "hash", "Agent " + email, Now);
        db.Users.Add(agent);
        await db.SaveChangesAsync();

        var issuer = new JwtTokenService(
            Options.Create(new JwtOptions { Issuer = "identity-api", Audience = "tours-api", SigningKey = SigningKey }),
            TimeProvider.System);
        return (agent, issuer.Issue(agent).Token);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }

    private void EnsureDatabase()
    {
        using var scope = Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ToursDbContext>().Database.EnsureCreated();
    }
}
