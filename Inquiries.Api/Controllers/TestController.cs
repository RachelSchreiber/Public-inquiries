using Microsoft.AspNetCore.Mvc;

namespace Inquiries.Api.Controllers;

/// <summary>
/// Controller for testing error handling middleware functionality.
/// This controller should be removed in production.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = false)] // Set to true in production to hide from Swagger
public class TestController : ControllerBase
{
    private readonly ILogger<TestController> _logger;

    public TestController(ILogger<TestController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Test endpoint that throws an unhandled exception to demonstrate global error handling.
    /// </summary>
    /// <returns>This endpoint always throws an exception</returns>
    /// <response code="500">Returns a ProblemDetails response with traceId</response>
    [HttpGet("exception")]
    public ActionResult TestException()
    {
        _logger.LogInformation("Testing exception handling...");
        throw new InvalidOperationException("This is a test exception to demonstrate global error handling middleware.");
    }

    /// <summary>
    /// Test endpoint that throws an ArgumentException to demonstrate different error types.
    /// </summary>
    /// <returns>This endpoint always throws an ArgumentException</returns>
    /// <response code="400">Returns a ProblemDetails response with traceId</response>
    [HttpGet("argument-exception")]
    public ActionResult TestArgumentException()
    {
        _logger.LogInformation("Testing argument exception handling...");
        throw new ArgumentException("This is a test ArgumentException to demonstrate error type handling.");
    }

    /// <summary>
    /// Test endpoint that throws an UnauthorizedAccessException.
    /// </summary>
    /// <returns>This endpoint always throws an UnauthorizedAccessException</returns>
    /// <response code="401">Returns a ProblemDetails response with traceId</response>
    [HttpGet("unauthorized")]
    public ActionResult TestUnauthorized()
    {
        _logger.LogInformation("Testing unauthorized exception handling...");
        throw new UnauthorizedAccessException("This is a test UnauthorizedAccessException.");
    }

    /// <summary>
    /// Test endpoint that returns a successful response to verify normal operation.
    /// </summary>
    /// <returns>A simple success message</returns>
    /// <response code="200">Returns a success message</response>
    [HttpGet("success")]
    public ActionResult<object> TestSuccess()
    {
        _logger.LogInformation("Testing successful response...");
        return Ok(new
        {
            Message = "This endpoint works correctly!",
            Timestamp = DateTime.UtcNow,
            TraceId = HttpContext.TraceIdentifier
        });
    }

    /// <summary>
    /// Test CORS by returning headers information.
    /// </summary>
    /// <returns>Information about the request headers</returns>
    /// <response code="200">Returns request header information</response>
    [HttpGet("cors")]
    public ActionResult<object> TestCors()
    {
        _logger.LogInformation("Testing CORS configuration...");
        
        var corsHeaders = HttpContext.Request.Headers
            .Where(h => h.Key.StartsWith("Origin", StringComparison.OrdinalIgnoreCase) || 
                       h.Key.StartsWith("Access-Control", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(h => h.Key, h => h.Value.ToString());

        return Ok(new
        {
            Message = "CORS test endpoint",
            RequestHeaders = corsHeaders,
            TraceId = HttpContext.TraceIdentifier,
            Method = HttpContext.Request.Method,
            Origin = HttpContext.Request.Headers["Origin"].FirstOrDefault() ?? "Not specified"
        });
    }
}
