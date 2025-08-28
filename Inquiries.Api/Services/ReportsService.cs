using Inquiries.Api.DTOs;
using Inquiries.Api.Repositories;
using System.Globalization;

namespace Inquiries.Api.Services;

public interface IReportsService
{
    Task<ServiceResult<MonthlyReportResponse>> GetMonthlyReportAsync(int year, int month);
}

public class ReportsService : IReportsService
{
    private readonly IInquiryRepository _repository;
    private readonly List<string> _validDepartments = new()
    {
        "Sales", "Marketing", "Support", "HR", "Finance", "IT", "Operations", "Legal"
    };

    public ReportsService(IInquiryRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<MonthlyReportResponse>> GetMonthlyReportAsync(int year, int month)
    {
        try
        {
            // Validate input parameters
            if (year < 2000 || year > DateTime.UtcNow.Year + 1)
            {
                return ServiceResult<MonthlyReportResponse>.Failure("Invalid year. Year must be between 2000 and next year.");
            }

            if (month < 1 || month > 12)
            {
                return ServiceResult<MonthlyReportResponse>.Failure("Invalid month. Month must be between 1 and 12.");
            }

            // Call stored procedure to get monthly report data
            var departmentStats = await _repository.GetMonthlyReportFromStoredProcedureAsync(year, month);

            var monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);

            var report = new MonthlyReportResponse
            {
                Year = year,
                Month = month,
                MonthName = monthName,
                DepartmentStats = departmentStats.Select(kvp => new DepartmentStats
                {
                    Department = kvp.Key,
                    CurrentMonth = kvp.Value,
                    // Set other properties to 0 for now since stored procedure only returns current month data
                    PreviousMonth = 0,
                    LastYearSameMonth = 0,
                    DiffFromPrev = 0,
                    DiffFromLastYear = 0,
                    PercentChangeFromPrev = 0,
                    PercentChangeFromLastYear = 0
                }).ToList(),
                GeneratedAt = DateTime.UtcNow
            };

            return ServiceResult<MonthlyReportResponse>.Success(report);
        }
        catch (Exception ex)
        {
            return ServiceResult<MonthlyReportResponse>.Failure($"Error generating monthly report: {ex.Message}");
        }
    }
}
