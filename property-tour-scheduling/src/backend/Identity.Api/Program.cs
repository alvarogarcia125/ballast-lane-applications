using Scalar.AspNetCore;
using Tours.Application;
using Tours.Infrastructure;
using Tours.Infrastructure.Web;

var builder = WebApplication.CreateBuilder(args);

// Machine-specific overrides (e.g. a local SQL Server password). Git-ignored: appsettings.*.local.json.
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.local.json", optional: true, reloadOnChange: true);

builder.Services
    .AddAuthUseCases()
    .AddInfrastructure(builder.Configuration)
    .AddJwtIssuing(builder.Configuration)
    .AddWebApiDefaults(builder.Configuration)
    .AddOpenApi();

var app = builder.Build();

app.UseWebApiDefaults();
app.MapOpenApi();
app.MapScalarApiReference();

await app.RunAsync();

/// <summary>Entry point; public so WebApplicationFactory can host it in the tests.</summary>
public partial class Program;
