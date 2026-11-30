using Scalar.AspNetCore;
using Tours.Application;
using Tours.Infrastructure;
using Tours.Infrastructure.Web;

var builder = WebApplication.CreateBuilder(args);

// Machine-specific overrides (e.g. a local SQL Server password). Git-ignored: appsettings.*.local.json.
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.local.json", optional: true, reloadOnChange: true);

builder.Services
    .AddTourUseCases()
    .AddInfrastructure(builder.Configuration)
    .AddWebApiDefaults(builder.Configuration)
    .AddOpenApi();

var app = builder.Build();

app.UseWebApiDefaults();
app.MapOpenApi();
app.MapScalarApiReference();

// Applies migrations (when Seed:ApplyMigrations is true) and seeds the demo agents and tours.
await app.Services.InitializeDatabaseAsync();

await app.RunAsync();

/// <summary>Entry point; public so WebApplicationFactory can host it in the integration tests.</summary>
public partial class Program;
