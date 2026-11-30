using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Tours.Application.DTOs;
using Tours.Application.Services;
using Tours.Application.Validation;

namespace Tours.Application;

public static class DependencyInjection
{
    /// <summary>Tour, slot and property use cases (Tours.Api).</summary>
    public static IServiceCollection AddTourUseCases(this IServiceCollection services)
    {
        services.AddScoped<TourService>();
        services.AddScoped<SlotService>();
        services.AddScoped<PropertyService>();
        services.AddSingleton<IValidator<TourRequest>, TourRequestValidator>();
        services.AddSingleton<IValidator<ChangeStatusRequest>, ChangeStatusRequestValidator>();
        return services;
    }

    /// <summary>Register and login use cases (Identity.Api). Needs an ITokenService.</summary>
    public static IServiceCollection AddAuthUseCases(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddSingleton<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddSingleton<IValidator<LoginRequest>, LoginRequestValidator>();
        return services;
    }
}
