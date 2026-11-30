using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskManagement.Api.IntegrationTests;

/// <summary>
/// Hosts the real API. Uses TASKMANAGEMENT_TEST_SQL when set; tests that only check authentication never touch the database.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string SigningKey = "integration-tests-signing-key-0123456789";
    public const string Issuer = "task-management-api";
    public const string Audience = "task-management-clients";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:TaskManagement",
            Environment.GetEnvironmentVariable("TASKMANAGEMENT_TEST_SQL")
            ?? "Server=localhost,1433;Database=TaskManagement_ApiTests;TrustServerCertificate=True");
        builder.UseSetting("Jwt:SigningKey", SigningKey);
    }
}
