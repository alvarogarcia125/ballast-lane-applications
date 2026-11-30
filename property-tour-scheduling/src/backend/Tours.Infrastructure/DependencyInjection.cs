using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tours.Application.Interfaces;
using Tours.Domain.Tours;
using Tours.Infrastructure.Repositories;
using Tours.Infrastructure.Seeding;
using Tours.Infrastructure.Security;

namespace Tours.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "ToursDb";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ToursDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString(ConnectionStringName),
                sql => sql.EnableRetryOnFailure()));

        services.AddScoped<ITourRepository, TourRepository>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IProspectRepository, ProspectRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        services.Configure<BusinessHoursOptions>(configuration.GetSection(BusinessHoursOptions.SectionName));
        services.AddSingleton(sp =>
        {
            var o = sp.GetRequiredService<IOptions<BusinessHoursOptions>>().Value;
            return new BusinessHours(TimeZoneInfo.FindSystemTimeZoneById(o.TimeZone), o.OpensAt, o.ClosesAt);
        });

        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SectionName));
        services.AddScoped<DemoDataSeeder>();

        return services;
    }

    /// <summary>JWT issuing (Identity.Api). Validation lives in each API's auth setup.</summary>
    public static IServiceCollection AddJwtIssuing(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddJwtOptions(configuration);
        services.AddSingleton<ITokenService, JwtTokenService>();
        return services;
    }

    public static IServiceCollection AddJwtOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        return services;
    }
}
