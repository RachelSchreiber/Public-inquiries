using Inquiries.Api.Models;
using Inquiries.Api.DTOs;

namespace Inquiries.Api.Repositories;

public interface IInquiryRepository
{
    Task<Inquiry?> GetByIdAsync(Guid id);
    Task<IEnumerable<Inquiry>> GetAllAsync();
    Task<PagedResult<Inquiry>> GetPagedAsync(InquiryQueryParameters queryParameters);
    Task<IEnumerable<Inquiry>> GetByEmailAsync(string email);
    Task<IEnumerable<Inquiry>> GetByDepartmentAsync(string department);
    Task<Inquiry> AddAsync(Inquiry inquiry);
    Task<Inquiry> UpdateAsync(Inquiry inquiry);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<int> CountAsync();
    Task<int> CountByMonthAndDepartmentAsync(int year, int month, string department);
    Task<Dictionary<string, int>> GetInquiryCountsByDepartmentForMonthAsync(int year, int month);
    Task<Dictionary<string, int>> GetMonthlyReportFromStoredProcedureAsync(int year, int month);
    Task SaveChangesAsync();
}
