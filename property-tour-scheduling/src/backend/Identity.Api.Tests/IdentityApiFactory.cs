using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tours.Infrastructure;

namespace Identity.Api.Tests;

/// <summary>Hosts the real Identity.Api in memory on SQLite.</summary>
public sealed class IdentityApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public IdentityApiFactory() => _connection.Open();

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
        builder.UseSetting("Jwt:SigningKey", "identity-tests-signing-key-0123456789");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ToursDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ToursDbContext>>();
            services.AddDbContext<ToursDbContext>(o => o.UseSqlite(_connection));
        });
    }

    protected override void ConfigureClient(HttpClient client)
    {
        base.ConfigureClient(client);
        using var scope = Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ToursDbContext>().Database.EnsureCreated();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
