using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tours.Application.Exceptions;
using Tours.Domain.Helpers;

namespace Tours.Infrastructure.Web;

/// <summary>
/// Maps business errors to RFC 9457 problem details with a stable <c>code</c> extension the UI can switch on.
/// Anything else falls through to the default 500 handler (no stack traces leak).
/// </summary>
public sealed class ProblemDetailsExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public const string ValidationFailedCode = "validation_failed";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is ValidationException validation)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

            return await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Detail = validation.Errors.FirstOrDefault()?.ErrorMessage ?? "One or more fields are invalid.",
                    Extensions = { ["code"] = ValidationFailedCode },
                },
            });
        }

        int status;
        string title;
        string code;

        switch (exception)
        {
            case DomainException e:
                status = StatusCodes.Status400BadRequest;
                title = "Business rule violated";
                code = e.Code;
                break;
            case NotFoundException e:
                status = StatusCodes.Status404NotFound;
                title = "Not found";
                code = e.Code;
                break;
            case ConflictException e:
                status = StatusCodes.Status409Conflict;
                title = "Conflict";
                code = e.Code;
                break;
            case UnauthorizedException e:
                status = StatusCodes.Status401Unauthorized;
                title = "Unauthorized";
                code = e.Code;
                break;
            default:
                // Unknown error: let the default handler return a generic 500.
                return false;
        }

        httpContext.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message,
                Extensions = { ["code"] = code },
            },
        });
    }
}
