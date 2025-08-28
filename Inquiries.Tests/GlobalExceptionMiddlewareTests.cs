using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using Xunit.Abstractions;

namespace Inquiries.Tests;

public class GlobalExceptionMiddlewareTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly ITestOutputHelper _output;

    public GlobalExceptionMiddlewareTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    {
        _factory = factory;
        _output = output;
    }

    [Fact]
    public async Task TestController_Exception_ReturnsInternalServerErrorWithProblemDetails()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/test/exception");

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var content = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"Response: {content}");

        var problemDetails = JsonSerializer.Deserialize<JsonElement>(content);
        
        Assert.True(problemDetails.TryGetProperty("status", out var status));
        Assert.Equal(500, status.GetInt32());
        
        Assert.True(problemDetails.TryGetProperty("title", out var title));
        Assert.Equal("Internal Server Error", title.GetString());
        
        Assert.True(problemDetails.TryGetProperty("traceId", out var traceId));
        Assert.False(string.IsNullOrEmpty(traceId.GetString()));
        
        Assert.True(problemDetails.TryGetProperty("timestamp", out var timestamp));
        Assert.False(string.IsNullOrEmpty(timestamp.GetString()));
    }

    [Fact]
    public async Task TestController_ArgumentException_ReturnsBadRequestWithProblemDetails()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/test/argument-exception");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var content = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"Response: {content}");

        var problemDetails = JsonSerializer.Deserialize<JsonElement>(content);
        
        Assert.True(problemDetails.TryGetProperty("status", out var status));
        Assert.Equal(400, status.GetInt32());
        
        Assert.True(problemDetails.TryGetProperty("title", out var title));
        Assert.Equal("Bad Request", title.GetString());
        
        Assert.True(problemDetails.TryGetProperty("traceId", out var traceId));
        Assert.False(string.IsNullOrEmpty(traceId.GetString()));
    }

    [Fact]
    public async Task TestController_UnauthorizedException_ReturnsUnauthorizedWithProblemDetails()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/test/unauthorized");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var content = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"Response: {content}");

        var problemDetails = JsonSerializer.Deserialize<JsonElement>(content);
        
        Assert.True(problemDetails.TryGetProperty("status", out var status));
        Assert.Equal(401, status.GetInt32());
        
        Assert.True(problemDetails.TryGetProperty("title", out var title));
        Assert.Equal("Unauthorized", title.GetString());
    }

    [Fact]
    public async Task TestController_Success_ReturnsOkWithoutProblemDetails()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/test/success");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var content = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"Success Response: {content}");

        var successResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        Assert.True(successResponse.TryGetProperty("message", out var message));
        Assert.Equal("This endpoint works correctly!", message.GetString());
        
        Assert.True(successResponse.TryGetProperty("traceId", out var traceId));
        Assert.False(string.IsNullOrEmpty(traceId.GetString()));
    }

    [Fact]
    public async Task ProblemDetails_IncludesDevelopmentInformation_InDevelopmentEnvironment()
    {
        // Arrange
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
        }).CreateClient();

        // Act
        var response = await client.GetAsync("/api/test/exception");

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var problemDetails = JsonSerializer.Deserialize<JsonElement>(content);
        
        // In development, should include debugging information
        Assert.True(problemDetails.TryGetProperty("exception", out var exception));
        Assert.Equal("InvalidOperationException", exception.GetString());
        
        Assert.True(problemDetails.TryGetProperty("stackTrace", out var stackTrace));
        Assert.False(string.IsNullOrEmpty(stackTrace.GetString()));
    }

    [Fact]
    public async Task CORS_Headers_ArePresent_InDevelopmentEnvironment()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act - Make a request with Origin header to test CORS
        client.DefaultRequestHeaders.Add("Origin", "http://localhost:3000");
        var response = await client.GetAsync("/api/test/cors");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Check for CORS headers in response
        Assert.True(response.Headers.Contains("Access-Control-Allow-Origin") || 
                   response.Headers.Any(h => h.Key.StartsWith("Access-Control")));
    }

    [Fact]
    public async Task ExistingEndpoints_StillWork_WithNewMiddleware()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act - Test that existing inquiries endpoints still work
        var response = await client.GetAsync("/api/inquiries");

        // Assert
        _output.WriteLine($"Status Code: {response.StatusCode} ({(int)response.StatusCode})");
        _output.WriteLine($"IsSuccessStatusCode: {response.IsSuccessStatusCode}");
        _output.WriteLine($"Content Length: {(await response.Content.ReadAsStringAsync()).Length}");
        
        // Check status code directly instead of IsSuccessStatusCode
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"Inquiries Response Length: {content.Length}");
        
        // Should be able to deserialize as PagedResult
        var result = JsonSerializer.Deserialize<JsonElement>(content);
        
        var hasItems = result.TryGetProperty("items", out var items);
        var hasTotalCount = result.TryGetProperty("totalCount", out var totalCount);
        var hasPage = result.TryGetProperty("page", out var page); // Use 'page' not 'pageNumber'
        
        Assert.True(hasItems, "Missing 'items' property");
        Assert.True(hasTotalCount, "Missing 'totalCount' property");
        Assert.True(hasPage, "Missing 'page' property");
    }
}
