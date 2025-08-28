using Microsoft.AspNetCore.Mvc;
using Inquiries.Api.Services;
using Inquiries.Api.DTOs;

namespace Inquiries.Api.Controllers;

/// <summary>
/// Controller for generating reports and analytics on inquiries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReportsController : ControllerBase
{
    private readonly IReportsService _reportsService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportsService reportsService, ILogger<ReportsController> logger)
    {
        _reportsService = reportsService;
        _logger = logger;
    }

    /// <summary>
    /// Get monthly report with inquiry statistics by department.
    /// </summary>
    /// <param name="year">The year for the report (e.g., 2024)</param>
    /// <param name="month">The month for the report (1-12)</param>
    /// <returns>Monthly report with department statistics and comparisons</returns>
    /// <response code="200">Returns the monthly report</response>
    /// <response code="400">If the year or month parameters are invalid</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("monthly")]
    [ProducesResponseType(typeof(MonthlyReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MonthlyReportResponse>> GetMonthlyReport(
        [FromQuery] int year = 0, 
        [FromQuery] int month = 0)
    {
        try
        {
            // Use current month/year if not provided
            if (year == 0 || month == 0)
            {
                var now = DateTime.UtcNow;
                year = year == 0 ? now.Year : year;
                month = month == 0 ? now.Month : month;
            }

            _logger.LogInformation("Generating monthly report for {Year}-{Month:D2}", year, month);

            var result = await _reportsService.GetMonthlyReportAsync(year, month);

            if (!result.IsSuccess)
            {
                var errorMessage = string.Join("; ", result.Errors);
                _logger.LogWarning("Failed to generate monthly report for {Year}-{Month:D2}: {Error}", 
                    year, month, errorMessage);

                return Problem(
                    detail: errorMessage,
                    title: "Report Generation Failed",
                    statusCode: StatusCodes.Status400BadRequest,
                    type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1"
                );
            }

            _logger.LogInformation("Successfully generated monthly report for {Year}-{Month:D2} with {DepartmentCount} departments", 
                year, month, result.Data!.DepartmentStats.Count);

            return Ok(result.Data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error generating monthly report for {Year}-{Month:D2}", year, month);

            return Problem(
                detail: "An unexpected error occurred while generating the report.",
                title: "Internal Server Error",
                statusCode: StatusCodes.Status500InternalServerError,
                type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"
            );
        }
    }

    /// <summary>
    /// Get yearly summary with total inquiries by department.
    /// </summary>
    /// <param name="year">The year for the summary (e.g., 2024)</param>
    /// <returns>Yearly summary with department totals</returns>
    /// <response code="200">Returns the yearly summary</response>
    /// <response code="400">If the year parameter is invalid</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("yearly")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<object>> GetYearlySummary([FromQuery] int year = 0)
    {
        try
        {
            // Use current year if not provided
            if (year == 0)
            {
                year = DateTime.UtcNow.Year;
            }

            if (year < 2000 || year > DateTime.UtcNow.Year + 1)
            {
                return Problem(
                    detail: "Invalid year. Year must be between 2000 and next year.",
                    title: "Invalid Parameter",
                    statusCode: StatusCodes.Status400BadRequest,
                    type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1"
                );
            }

            _logger.LogInformation("Generating yearly summary for {Year}", year);

            // Generate reports for all 12 months and aggregate
            var monthlyTotals = new Dictionary<string, int>();
            var totalInquiries = 0;

            for (int month = 1; month <= 12; month++)
            {
                var monthlyResult = await _reportsService.GetMonthlyReportAsync(year, month);
                if (monthlyResult.IsSuccess)
                {
                    foreach (var dept in monthlyResult.Data!.DepartmentStats)
                    {
                        if (!monthlyTotals.ContainsKey(dept.Department))
                        {
                            monthlyTotals[dept.Department] = 0;
                        }
                        monthlyTotals[dept.Department] += dept.CurrentMonth;
                        totalInquiries += dept.CurrentMonth;
                    }
                }
            }

            var summary = new
            {
                Year = year,
                TotalInquiries = totalInquiries,
                DepartmentTotals = monthlyTotals.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value),
                GeneratedAt = DateTime.UtcNow
            };

            _logger.LogInformation("Successfully generated yearly summary for {Year} with {TotalInquiries} total inquiries", 
                year, totalInquiries);

            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error generating yearly summary for {Year}", year);

            return Problem(
                detail: "An unexpected error occurred while generating the yearly summary.",
                title: "Internal Server Error",
                statusCode: StatusCodes.Status500InternalServerError,
                type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"
            );
        }
    }
}
