using Microsoft.EntityFrameworkCore;
using Inquiries.Api.Data;
using Inquiries.Api.Models;
using Inquiries.Api.DTOs;

namespace Inquiries.Api.Repositories;

public class InquiryRepository : IInquiryRepository
{
    private readonly AppDbContext _context;

    public InquiryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Inquiry?> GetByIdAsync(Guid id)
    {
        return await _context.Inquiries.FindAsync(id);
    }

    public async Task<IEnumerable<Inquiry>> GetAllAsync()
    {
        return await _context.Inquiries
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<PagedResult<Inquiry>> GetPagedAsync(InquiryQueryParameters queryParameters)
    {
        var query = _context.Inquiries.AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(queryParameters.Department))
        {
            var allInquiries = await query.ToListAsync();
            var filteredByDepartment = allInquiries
                .Where(i => i.Departments.Any(d => d.Equals(queryParameters.Department, StringComparison.OrdinalIgnoreCase)))
                .AsQueryable();
            query = filteredByDepartment.AsQueryable();
        }

        if (queryParameters.DateFrom.HasValue)
        {
            query = query.Where(i => i.CreatedAtUtc >= queryParameters.DateFrom.Value);
        }

        if (queryParameters.DateTo.HasValue)
        {
            var dateTo = queryParameters.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(i => i.CreatedAtUtc <= dateTo);
        }

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            var searchTerm = queryParameters.Search.ToLower();
            query = query.Where(i => 
                i.Name.ToLower().Contains(searchTerm) ||
                i.Email.ToLower().Contains(searchTerm) ||
                i.Description.ToLower().Contains(searchTerm));
        }

        // Get total count before paging
        var totalCount = await query.CountAsync();

        // Apply paging and ordering
        var items = await query
            .OrderByDescending(i => i.CreatedAtUtc)
            .Skip((queryParameters.Page - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToListAsync();

        return new PagedResult<Inquiry>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParameters.Page,
            PageSize = queryParameters.PageSize
        };
    }

    public async Task<IEnumerable<Inquiry>> GetByEmailAsync(string email)
    {
        return await _context.Inquiries
            .Where(i => i.Email.ToLower() == email.ToLower())
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inquiry>> GetByDepartmentAsync(string department)
    {
        var allInquiries = await _context.Inquiries
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync();
            
        return allInquiries
            .Where(i => i.Departments.Any(d => d.Equals(department, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public async Task<Inquiry> AddAsync(Inquiry inquiry)
    {
        _context.Inquiries.Add(inquiry);
        await SaveChangesAsync();
        return inquiry;
    }

    public async Task<Inquiry> UpdateAsync(Inquiry inquiry)
    {
        _context.Entry(inquiry).State = EntityState.Modified;
        await SaveChangesAsync();
        return inquiry;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var inquiry = await GetByIdAsync(id);
        if (inquiry == null)
            return false;

        _context.Inquiries.Remove(inquiry);
        await SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Inquiries.AnyAsync(i => i.Id == id);
    }

    public async Task<int> CountAsync()
    {
        return await _context.Inquiries.CountAsync();
    }

    public async Task<int> CountByMonthAndDepartmentAsync(int year, int month, string department)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var allInquiries = await _context.Inquiries
            .Where(i => i.CreatedAtUtc >= startDate && i.CreatedAtUtc <= endDate)
            .ToListAsync();

        return allInquiries
            .Where(i => i.Departments.Any(d => d.Equals(department, StringComparison.OrdinalIgnoreCase)))
            .Count();
    }

    public async Task<Dictionary<string, int>> GetInquiryCountsByDepartmentForMonthAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var inquiries = await _context.Inquiries
            .Where(i => i.CreatedAtUtc >= startDate && i.CreatedAtUtc <= endDate)
            .ToListAsync();

        var departmentCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var inquiry in inquiries)
        {
            foreach (var department in inquiry.Departments)
            {
                if (departmentCounts.ContainsKey(department))
                {
                    departmentCounts[department]++;
                }
                else
                {
                    departmentCounts[department] = 1;
                }
            }
        }

        return departmentCounts;
    }

    public async Task<Dictionary<string, int>> GetMonthlyReportFromStoredProcedureAsync(int year, int month)
    {
        var yearParam = new Microsoft.Data.SqlClient.SqlParameter("@Year", year);
        var monthParam = new Microsoft.Data.SqlClient.SqlParameter("@Month", month);

        var results = await _context.Database
            .SqlQueryRaw<ReportResult>("EXEC GetMonthlyDepartmentReport @Year, @Month", yearParam, monthParam)
            .ToListAsync();

        return results.ToDictionary(r => r.Department, r => r.Count);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
