using Moq;
using Inquiries.Api.Services;
using Inquiries.Api.Repositories;
using Inquiries.Api.DTOs;

namespace Inquiries.Tests;

public class ReportsServiceTests
{
    private readonly Mock<IInquiryRepository> _mockRepository;
    private readonly ReportsService _service;

    public ReportsServiceTests()
    {
        _mockRepository = new Mock<IInquiryRepository>();
        _service = new ReportsService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_ValidYearAndMonth_ReturnsSuccessResult()
    {
        // Arrange
        var year = 2024;
        var month = 8;
        var currentMonthCounts = new Dictionary<string, int>
        {
            ["Sales"] = 5,
            ["Support"] = 3,
            ["Marketing"] = 2
        };
        var previousMonthCounts = new Dictionary<string, int>
        {
            ["Sales"] = 3,
            ["Support"] = 4,
            ["Marketing"] = 1
        };
        var lastYearCounts = new Dictionary<string, int>
        {
            ["Sales"] = 4,
            ["Support"] = 2,
            ["Marketing"] = 3
        };

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 8))
                      .ReturnsAsync(currentMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 7))
                      .ReturnsAsync(previousMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 8))
                      .ReturnsAsync(lastYearCounts);

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(2024, result.Data.Year);
        Assert.Equal(8, result.Data.Month);
        Assert.True(result.Data.MonthName.Length > 0); // Don't check exact month name due to localization
        
        var salesStats = result.Data.DepartmentStats.First(d => d.Department == "Sales");
        Assert.Equal(5, salesStats.CurrentMonth);
        Assert.Equal(3, salesStats.PreviousMonth);
        Assert.Equal(4, salesStats.LastYearSameMonth);
        Assert.Equal(2, salesStats.DiffFromPrev); // 5 - 3
        Assert.Equal(1, salesStats.DiffFromLastYear); // 5 - 4
        Assert.Equal(66.67m, salesStats.PercentChangeFromPrev); // (5-3)/3 * 100
        Assert.Equal(25m, salesStats.PercentChangeFromLastYear); // (5-4)/4 * 100
    }

    [Fact]
    public async Task GetMonthlyReportAsync_JanuaryMonth_CalculatesPreviousMonthCorrectly()
    {
        // Arrange
        var year = 2024;
        var month = 1; // January
        var currentMonthCounts = new Dictionary<string, int> { ["Sales"] = 5 };
        var previousMonthCounts = new Dictionary<string, int> { ["Sales"] = 3 }; // December 2023
        var lastYearCounts = new Dictionary<string, int> { ["Sales"] = 4 }; // January 2023

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 1))
                      .ReturnsAsync(currentMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 12)) // Previous month is December 2023
                      .ReturnsAsync(previousMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 1)) // Last year same month
                      .ReturnsAsync(lastYearCounts);

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.True(result.IsSuccess);
        _mockRepository.Verify(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 12), Times.Once);
        _mockRepository.Verify(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 1), Times.Once);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_ZeroPreviousMonthCount_CalculatesPercentageCorrectly()
    {
        // Arrange
        var year = 2024;
        var month = 8;
        var currentMonthCounts = new Dictionary<string, int> { ["Sales"] = 5 };
        var previousMonthCounts = new Dictionary<string, int>(); // No data for Sales in previous month
        var lastYearCounts = new Dictionary<string, int> { ["Sales"] = 0 }; // Zero count last year

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 8))
                      .ReturnsAsync(currentMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 7))
                      .ReturnsAsync(previousMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 8))
                      .ReturnsAsync(lastYearCounts);

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.True(result.IsSuccess);
        var salesStats = result.Data!.DepartmentStats.First(d => d.Department == "Sales");
        Assert.Equal(5, salesStats.CurrentMonth);
        Assert.Equal(0, salesStats.PreviousMonth);
        Assert.Equal(0, salesStats.LastYearSameMonth);
        Assert.Equal(5, salesStats.DiffFromPrev);
        Assert.Equal(5, salesStats.DiffFromLastYear);
        Assert.Equal(100m, salesStats.PercentChangeFromPrev); // 100% when previous is 0 and current > 0
        Assert.Equal(100m, salesStats.PercentChangeFromLastYear); // 100% when last year is 0 and current > 0
    }

    [Fact]
    public async Task GetMonthlyReportAsync_AllZeroCounts_CalculatesPercentageCorrectly()
    {
        // Arrange
        var year = 2024;
        var month = 8;
        var currentMonthCounts = new Dictionary<string, int>(); // No data
        var previousMonthCounts = new Dictionary<string, int>(); // No data
        var lastYearCounts = new Dictionary<string, int>(); // No data

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 8))
                      .ReturnsAsync(currentMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 7))
                      .ReturnsAsync(previousMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 8))
                      .ReturnsAsync(lastYearCounts);

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        
        // Should still include standard departments with zero counts
        Assert.Contains(result.Data.DepartmentStats, d => d.Department == "Sales");
        var salesStats = result.Data.DepartmentStats.First(d => d.Department == "Sales");
        Assert.Equal(0, salesStats.CurrentMonth);
        Assert.Equal(0, salesStats.PreviousMonth);
        Assert.Equal(0, salesStats.LastYearSameMonth);
        Assert.Equal(0m, salesStats.PercentChangeFromPrev);
        Assert.Equal(0m, salesStats.PercentChangeFromLastYear);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_InvalidYear_ReturnsFailureResult()
    {
        // Arrange
        var invalidYear = 1999;
        var month = 8;

        // Act
        var result = await _service.GetMonthlyReportAsync(invalidYear, month);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid year", result.Errors.FirstOrDefault() ?? "");
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_InvalidMonth_ReturnsFailureResult()
    {
        // Arrange
        var year = 2024;
        var invalidMonth = 13;

        // Act
        var result = await _service.GetMonthlyReportAsync(year, invalidMonth);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid month", result.Errors.FirstOrDefault() ?? "");
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(13)]
    public async Task GetMonthlyReportAsync_InvalidMonthValues_ReturnsFailureResult(int invalidMonth)
    {
        // Arrange
        var year = 2024;

        // Act
        var result = await _service.GetMonthlyReportAsync(year, invalidMonth);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid month", result.Errors.FirstOrDefault() ?? "");
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2050)] // Future year beyond next year
    public async Task GetMonthlyReportAsync_InvalidYearValues_ReturnsFailureResult(int invalidYear)
    {
        // Act
        var result = await _service.GetMonthlyReportAsync(invalidYear, 8);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid year", result.Errors.FirstOrDefault() ?? "");
    }

    [Fact]
    public async Task GetMonthlyReportAsync_RepositoryThrowsException_ReturnsFailureResult()
    {
        // Arrange
        var year = 2024;
        var month = 8;

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(It.IsAny<int>(), It.IsAny<int>()))
                      .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Error generating monthly report", result.Errors.FirstOrDefault() ?? "");
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_IncludesAllStandardDepartments_EvenWithoutData()
    {
        // Arrange
        var year = 2024;
        var month = 8;
        var currentMonthCounts = new Dictionary<string, int> { ["Sales"] = 5 }; // Only Sales has data
        var previousMonthCounts = new Dictionary<string, int>();
        var lastYearCounts = new Dictionary<string, int>();

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 8))
                      .ReturnsAsync(currentMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 7))
                      .ReturnsAsync(previousMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2023, 8))
                      .ReturnsAsync(lastYearCounts);

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.True(result.IsSuccess);
        var departmentNames = result.Data!.DepartmentStats.Select(d => d.Department).ToList();
        
        // Should include all standard departments
        Assert.Contains("Sales", departmentNames);
        Assert.Contains("Marketing", departmentNames);
        Assert.Contains("Support", departmentNames);
        Assert.Contains("HR", departmentNames);
        Assert.Contains("Finance", departmentNames);
        Assert.Contains("IT", departmentNames);
        Assert.Contains("Operations", departmentNames);
        Assert.Contains("Legal", departmentNames);
    }

    [Fact]
    public async Task GetMonthlyReportAsync_SeededDataScenario_CalculatesCorrectly()
    {
        // Arrange - This simulates the seeded data scenario
        var year = 2025; // Current year
        var month = 8; // August 2025

        // Current month (August 2025) - simulate some recent inquiries
        var currentMonthCounts = new Dictionary<string, int>
        {
            ["Sales"] = 2, // John Doe, Bob Johnson
            ["Marketing"] = 1, // Bob Johnson (appears in both Sales and Marketing)
            ["Support"] = 1, // Jane Smith
            ["HR"] = 1 // Alice Brown
        };

        // Previous month (July 2025) - simulate previous month data
        var previousMonthCounts = new Dictionary<string, int>
        {
            ["Finance"] = 1, // Charlie Wilson
            ["Support"] = 1 // Diana Lee
        };

        // Last year same month (August 2024) - simulate last year data
        var lastYearCounts = new Dictionary<string, int>
        {
            ["Sales"] = 1 // Eva Martinez
        };

        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2025, 8))
                      .ReturnsAsync(currentMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2025, 7))
                      .ReturnsAsync(previousMonthCounts);
        _mockRepository.Setup(r => r.GetInquiryCountsByDepartmentForMonthAsync(2024, 8))
                      .ReturnsAsync(lastYearCounts);

        // Act
        var result = await _service.GetMonthlyReportAsync(year, month);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(2025, result.Data.Year);
        Assert.Equal(8, result.Data.Month);
        Assert.True(result.Data.MonthName.Length > 0); // Don't check exact month name due to localization

        // Verify Sales department calculations
        var salesStats = result.Data.DepartmentStats.First(d => d.Department == "Sales");
        Assert.Equal(2, salesStats.CurrentMonth);
        Assert.Equal(0, salesStats.PreviousMonth); // No Sales inquiries in July
        Assert.Equal(1, salesStats.LastYearSameMonth);
        Assert.Equal(2, salesStats.DiffFromPrev); // 2 - 0
        Assert.Equal(1, salesStats.DiffFromLastYear); // 2 - 1
        Assert.Equal(100m, salesStats.PercentChangeFromPrev); // 100% when previous is 0
        Assert.Equal(100m, salesStats.PercentChangeFromLastYear); // (2-1)/1 * 100

        // Verify Support department calculations
        var supportStats = result.Data.DepartmentStats.First(d => d.Department == "Support");
        Assert.Equal(1, supportStats.CurrentMonth);
        Assert.Equal(1, supportStats.PreviousMonth);
        Assert.Equal(0, supportStats.LastYearSameMonth);
        Assert.Equal(0, supportStats.DiffFromPrev); // 1 - 1
        Assert.Equal(1, supportStats.DiffFromLastYear); // 1 - 0
        Assert.Equal(0m, supportStats.PercentChangeFromPrev); // (1-1)/1 * 100
        Assert.Equal(100m, supportStats.PercentChangeFromLastYear); // 100% when last year is 0

        // Verify Finance department (only had data in previous month)
        var financeStats = result.Data.DepartmentStats.First(d => d.Department == "Finance");
        Assert.Equal(0, financeStats.CurrentMonth);
        Assert.Equal(1, financeStats.PreviousMonth);
        Assert.Equal(0, financeStats.LastYearSameMonth);
        Assert.Equal(-1, financeStats.DiffFromPrev); // 0 - 1
        Assert.Equal(0, financeStats.DiffFromLastYear); // 0 - 0
        Assert.Equal(-100m, financeStats.PercentChangeFromPrev); // (0-1)/1 * 100
        Assert.Equal(0m, financeStats.PercentChangeFromLastYear); // 0% when both are 0
    }
}
