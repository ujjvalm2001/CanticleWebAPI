using CanticleWEB.API.Models;
using CanticleWEB.Domain.Exceptions;
using Serilog;
using FluentValidation;

namespace CanticleWEB.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (FluentValidation.ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation exception occurred");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse(ex.Message, "VALIDATION_ERROR");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Operation cancelled");
            context.Response.StatusCode = StatusCodes.Status408RequestTimeout;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse("Request timeout", "REQUEST_TIMEOUT");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (CanticleWEB.Domain.Exceptions.ApplicationException ex)
        {
            _logger.LogWarning(ex, "Application exception occurred with code: {ErrorCode}", ex.ErrorCode);
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse(ex.Message, ex.ErrorCode);
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found");
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse("Resource not found", "NOT_FOUND");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse("Unauthorized", "UNAUTHORIZED");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Invalid operation");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse("Invalid operation", "INVALID_OPERATION");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred: {ExceptionMessage}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            var response = ApiResponse.ErrorResponse(
                "An unexpected error occurred. Please contact support.",
                "INTERNAL_SERVER_ERROR");
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
