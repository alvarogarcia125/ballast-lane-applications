using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Common;

namespace TaskManagement.Api.Infrastructure;

/// <summary>Maps application and domain exceptions to RFC 9457 ProblemDetails. No stack traces leave the API.</summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        ProblemDetails problem;
        switch (exception)
        {
            case ValidationException validation:
                problem = new ValidationProblemDetails(
                    validation.Errors
                        .GroupBy(e => ToSnakeCase(e.PropertyName))
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "One or more validation errors occurred.",
                };
                break;
            case DomainException domain:
                problem = new ProblemDetails { Status = StatusCodes.Status400BadRequest, Title = "Business rule violated.", Detail = domain.Message };
                break;
            case NotFoundException notFound:
                problem = new ProblemDetails { Status = StatusCodes.Status404NotFound, Title = "Not found.", Detail = notFound.Message };
                break;
            case ConcurrencyConflictException conflict:
                problem = new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Concurrency conflict.", Detail = conflict.Message };
                break;
            case DuplicateEmailException duplicate:
                problem = new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Email already registered.", Detail = duplicate.Message };
                break;
            case InvalidCredentialsException invalid:
                problem = new ProblemDetails { Status = StatusCodes.Status401Unauthorized, Title = "Unauthorized.", Detail = invalid.Message };
                break;
            default:
                Log.Unhandled(_logger, exception);
                problem = new ProblemDetails { Status = StatusCodes.Status500InternalServerError, Title = "An unexpected error occurred." };
                break;
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    private static string ToSnakeCase(string propertyName) =>
        System.Text.Json.JsonNamingPolicy.SnakeCaseLower.ConvertName(propertyName);
}
