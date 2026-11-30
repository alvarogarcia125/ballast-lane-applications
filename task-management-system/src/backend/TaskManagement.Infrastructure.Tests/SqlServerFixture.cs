using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Tests;

/// <summary>
/// Runs the repositories against a real SQL Server test database, recreated from the migrations once per run.
/// Set TASKMANAGEMENT_TEST_SQL, for example
/// "Server=localhost,1433;Database=TaskManagement_Tests;User Id=sa;Password=...;TrustServerCertificate=True".
/// </summary>
public class SqlServerFixture : IAsyncLifetime
{
    public const string VariableName = "TASKMANAGEMENT_TEST_SQL";

    public string ConnectionString { get; } = Environment.GetEnvironmentVariable(VariableName)
        ?? throw new InvalidOperationException($"Set the {VariableName} environment variable to a SQL Server test database.");

    public TaskManagementDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TaskManagementDbContext>().UseSqlServer(ConnectionString).Options);

    public async Task InitializeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;
}
