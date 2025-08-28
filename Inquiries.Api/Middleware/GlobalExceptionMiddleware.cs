using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace Inquiries.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next, 
        ILogger<GlobalExceptionMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        
        _logger.LogError(exception, 
            "An unhandled exception occurred. TraceId: {TraceId}, Path: {Path}, Method: {Method}",
            traceId, context.Request.Path, context.Request.Method);

        var problemDetails = CreateProblemDetails(context, exception, traceId);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize(problemDetails, jsonOptions);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;

        await context.Response.WriteAsync(json);
    }

    private ProblemDetails CreateProblemDetails(HttpContext context, Exception exception, string traceId)
    {
        var statusCode = GetStatusCode(exception);
        var title = GetTitle(exception);
        var detail = GetDetail(exception);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
            Type = GetType(statusCode)
        };

        // Add traceId for correlation
        problemDetails.Extensions["traceId"] = traceId;

        // Add timestamp
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

        // In development, include additional debugging information
        if (_environment.IsDevelopment())
        {
            problemDetails.Extensions["exception"] = exception.GetType().Name;
            problemDetails.Extensions["stackTrace"] = exception.StackTrace;
            
            if (exception.InnerException != null)
            {
                problemDetails.Extensions["innerException"] = new
                {
                    Type = exception.InnerException.GetType().Name,
                    Message = exception.InnerException.Message
                };
            }
        }

        return problemDetails;
    }

    private static int GetStatusCode(Exception exception) => exception switch
    {
        ArgumentNullException => (int)HttpStatusCode.BadRequest,
        ArgumentException => (int)HttpStatusCode.BadRequest,
        UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
        NotImplementedException => (int)HttpStatusCode.NotImplemented,
        TimeoutException => (int)HttpStatusCode.RequestTimeout,
        _ => (int)HttpStatusCode.InternalServerError // InvalidOperationException and others
    };

    private static string GetTitle(Exception exception) => exception switch
    {
        ArgumentNullException => "Bad Request",
        ArgumentException => "Bad Request", 
        UnauthorizedAccessException => "Unauthorized",
        NotImplementedException => "Not Implemented",
        TimeoutException => "Request Timeout",
        _ => "Internal Server Error" // InvalidOperationException and others
    };

    private static string GetDetail(Exception exception) => exception switch
    {
        ArgumentNullException or ArgumentException => 
            "The request contains invalid parameters or data.",
        UnauthorizedAccessException => 
            "Access to the requested resource is denied.",
        NotImplementedException => 
            "The requested functionality is not yet implemented.",
        TimeoutException => 
            "The request timed out. Please try again later.",
        _ => "An unexpected error occurred while processing your request."
    };

    private static string GetType(int statusCode) => statusCode switch
    {
        400 => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
        401 => "https://datatracker.ietf.org/doc/html/rfc7235#section-3.1",
        404 => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4",
        408 => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.7",
        500 => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
        501 => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.2",
        _ => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"
    };
}
