using AccessMonitoringService.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace AccessMonitoringService.Api.Middleware;

public static class ExceptionHandlingExtensions
{
    public static void AddExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
    }
}

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }


    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An exception occurred: {ExceptionMessage}",
            exception.Message);

        var timestamp = DateTime.UtcNow;

        Models.ErrorResponse response;

        if (exception is DomainException domainException)
        {
            response = new Models.ErrorResponse
            {
                Code = domainException.Code,
                Message = domainException.Message,
                Timestamp = timestamp
            };

            httpContext.Response.StatusCode =
                StatusCodes.Status400BadRequest;
        }
        else if (exception is FluentValidation.ValidationException validationException)
        {
            response = new Models.ErrorResponse
            {
                Code = "Validation.Failed",
                Message = "One or more validation errors occurred.",
                Errors = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()),
                Timestamp = timestamp
            };

            httpContext.Response.StatusCode =
                StatusCodes.Status400BadRequest;
        }
        else
        {
            response = new Models.ErrorResponse
            {
                Code = "InternalServerError",
                Message = "An unexpected error occurred.",
                Timestamp = timestamp
            };

            httpContext.Response.StatusCode =
                StatusCodes.Status500InternalServerError;
        }

        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsJsonAsync(
            response,
            cancellationToken);

        return true;
    }

}
