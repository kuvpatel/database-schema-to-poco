
using Microsoft.AspNetCore.Mvc;
using Schema_to_POCO.Application.Exceptions;
using System.Text.Json;

namespace Schema_to_POCO.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problem = new ProblemDetails
        {
            Instance = context.Request.Path
        };

        switch (exception)
        {
            case ValidationException validationException:

                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                problem.Title = "Validation Failed";
                problem.Status = StatusCodes.Status400BadRequest;
                problem.Detail = validationException.Message;

                problem.Extensions["errors"] = validationException.Errors;

                break;

            case NotFoundException:

                context.Response.StatusCode = StatusCodes.Status404NotFound;

                problem.Title = "Not Found";
                problem.Status = StatusCodes.Status404NotFound;
                problem.Detail = exception.Message;

                break;

            case ConflictException:

                context.Response.StatusCode = StatusCodes.Status409Conflict;

                problem.Title = "Conflict";
                problem.Status = StatusCodes.Status409Conflict;
                problem.Detail = exception.Message;

                break;

            default:

                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                problem.Title = "Internal Server Error";
                problem.Status =
                    StatusCodes.Status500InternalServerError;

                problem.Detail =
                    "An unexpected error occurred.";

                break;
        }

        context.Response.ContentType = "application/problem+json";

        var json = JsonSerializer.Serialize(problem);

        await context.Response.WriteAsync(json);
    }
}