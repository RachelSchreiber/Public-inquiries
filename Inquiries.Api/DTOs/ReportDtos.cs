namespace Inquiries.Api.DTOs;

public class MonthlyReportRequest
{
    public int Year { get; set; } = DateTime.UtcNow.Year;
    public int Month { get; set; } = DateTime.UtcNow.Month;
}

public class MonthlyReportResponse
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public List<DepartmentStats> DepartmentStats { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class DepartmentStats
{
    public string Department { get; set; } = string.Empty;
    public int CurrentMonth { get; set; }
    public int PreviousMonth { get; set; }
    public int LastYearSameMonth { get; set; }
    public int DiffFromPrev { get; set; }
    public int DiffFromLastYear { get; set; }
    public decimal PercentChangeFromPrev { get; set; }
    public decimal PercentChangeFromLastYear { get; set; }
}

public class ReportResult
{
    public string Department { get; set; } = string.Empty;
    public int Count { get; set; }
}
