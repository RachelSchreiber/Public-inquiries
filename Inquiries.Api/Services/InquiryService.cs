using System.ComponentModel.DataAnnotations;
using Inquiries.Api.Models;
using Inquiries.Api.DTOs;
using Inquiries.Api.Extensions;
using Inquiries.Api.Repositories;

namespace Inquiries.Api.Services;

public interface IInquiryService
{
    Task<InquiryReadDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<InquiryReadDto>> GetAllAsync();
    Task<PagedResult<InquiryReadDto>> GetPagedAsync(InquiryQueryParameters queryParameters);
    Task<IEnumerable<InquiryReadDto>> GetByEmailAsync(string email);
    Task<IEnumerable<InquiryReadDto>> GetByDepartmentAsync(string department);
    Task<ServiceResult<InquiryReadDto>> CreateAsync(InquiryCreateDto createDto);
    Task<ServiceResult<InquiryReadDto>> UpdateAsync(Guid id, InquiryUpdateDto updateDto);
    Task<ServiceResult<bool>> DeleteAsync(Guid id);
    Task<int> GetCountAsync();
}

public class ServiceResult<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
    
    public static ServiceResult<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static ServiceResult<T> Failure(params string[] errors) => new() { IsSuccess = false, Errors = errors.ToList() };
}

public class InquiryService : IInquiryService
{
    private readonly IInquiryRepository _repository;
    private readonly List<string> _validDepartments = new()
    {
        "Sales", "Marketing", "Support", "HR", "Finance", "IT", "Operations", "Legal"
    };

    public InquiryService(IInquiryRepository repository)
    {
        _repository = repository;
    }

    public async Task<InquiryReadDto?> GetByIdAsync(Guid id)
    {
        var inquiry = await _repository.GetByIdAsync(id);
        return inquiry?.ToReadDto();
    }

    public async Task<IEnumerable<InquiryReadDto>> GetAllAsync()
    {
        var inquiries = await _repository.GetAllAsync();
        return inquiries.Select(i => i.ToReadDto());
    }

    public async Task<PagedResult<InquiryReadDto>> GetPagedAsync(InquiryQueryParameters queryParameters)
    {
        var pagedResult = await _repository.GetPagedAsync(queryParameters);
        
        return new PagedResult<InquiryReadDto>
        {
            Items = pagedResult.Items.Select(i => i.ToReadDto()),
            TotalCount = pagedResult.TotalCount,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize
        };
    }

    public async Task<IEnumerable<InquiryReadDto>> GetByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Enumerable.Empty<InquiryReadDto>();

        var inquiries = await _repository.GetByEmailAsync(email);
        return inquiries.Select(i => i.ToReadDto());
    }

    public async Task<IEnumerable<InquiryReadDto>> GetByDepartmentAsync(string department)
    {
        if (string.IsNullOrWhiteSpace(department))
            return Enumerable.Empty<InquiryReadDto>();

        var inquiries = await _repository.GetByDepartmentAsync(department);
        return inquiries.Select(i => i.ToReadDto());
    }

    public async Task<ServiceResult<InquiryReadDto>> CreateAsync(InquiryCreateDto createDto)
    {
        // Validate the DTO
        var validationErrors = ValidateCreateDto(createDto);
        if (validationErrors.Any())
            return ServiceResult<InquiryReadDto>.Failure(validationErrors.ToArray());

        // Business logic validation
        var businessValidationErrors = await ValidateBusinessRulesForCreate(createDto);
        if (businessValidationErrors.Any())
            return ServiceResult<InquiryReadDto>.Failure(businessValidationErrors.ToArray());

        try
        {
            var inquiry = createDto.ToEntity();
            var createdInquiry = await _repository.AddAsync(inquiry);
            return ServiceResult<InquiryReadDto>.Success(createdInquiry.ToReadDto());
        }
        catch (Exception ex)
        {
            return ServiceResult<InquiryReadDto>.Failure($"Error creating inquiry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<InquiryReadDto>> UpdateAsync(Guid id, InquiryUpdateDto updateDto)
    {
        // Check if inquiry exists
        var existingInquiry = await _repository.GetByIdAsync(id);
        if (existingInquiry == null)
            return ServiceResult<InquiryReadDto>.Failure("Inquiry not found");

        // Validate the DTO
        var validationErrors = ValidateUpdateDto(updateDto);
        if (validationErrors.Any())
            return ServiceResult<InquiryReadDto>.Failure(validationErrors.ToArray());

        // Business logic validation
        var businessValidationErrors = await ValidateBusinessRulesForUpdate(id, updateDto);
        if (businessValidationErrors.Any())
            return ServiceResult<InquiryReadDto>.Failure(businessValidationErrors.ToArray());

        try
        {
            existingInquiry.UpdateFromDto(updateDto);
            var updatedInquiry = await _repository.UpdateAsync(existingInquiry);
            return ServiceResult<InquiryReadDto>.Success(updatedInquiry.ToReadDto());
        }
        catch (Exception ex)
        {
            return ServiceResult<InquiryReadDto>.Failure($"Error updating inquiry: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        try
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                return ServiceResult<bool>.Failure("Inquiry not found");

            var result = await _repository.DeleteAsync(id);
            return ServiceResult<bool>.Success(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.Failure($"Error deleting inquiry: {ex.Message}");
        }
    }

    public async Task<int> GetCountAsync()
    {
        return await _repository.CountAsync();
    }

    private List<string> ValidateCreateDto(InquiryCreateDto createDto)
    {
        var errors = new List<string>();
        var validationContext = new ValidationContext(createDto);
        var validationResults = new List<ValidationResult>();

        if (!Validator.TryValidateObject(createDto, validationContext, validationResults, true))
        {
            errors.AddRange(validationResults.Select(vr => vr.ErrorMessage ?? "Validation error"));
        }

        // Additional custom validation
        if (createDto.Departments != null && createDto.Departments.Any())
        {
            var invalidDepartments = createDto.Departments
                .Where(d => !_validDepartments.Contains(d, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (invalidDepartments.Any())
            {
                errors.Add($"Invalid departments: {string.Join(", ", invalidDepartments)}. Valid departments are: {string.Join(", ", _validDepartments)}");
            }
        }

        return errors;
    }

    private List<string> ValidateUpdateDto(InquiryUpdateDto updateDto)
    {
        var errors = new List<string>();
        var validationContext = new ValidationContext(updateDto);
        var validationResults = new List<ValidationResult>();

        if (!Validator.TryValidateObject(updateDto, validationContext, validationResults, true))
        {
            errors.AddRange(validationResults.Select(vr => vr.ErrorMessage ?? "Validation error"));
        }

        // Additional custom validation
        if (updateDto.Departments != null && updateDto.Departments.Any())
        {
            var invalidDepartments = updateDto.Departments
                .Where(d => !_validDepartments.Contains(d, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (invalidDepartments.Any())
            {
                errors.Add($"Invalid departments: {string.Join(", ", invalidDepartments)}. Valid departments are: {string.Join(", ", _validDepartments)}");
            }
        }

        return errors;
    }

    private async Task<List<string>> ValidateBusinessRulesForCreate(InquiryCreateDto createDto)
    {
        var errors = new List<string>();

        // Business rule: Check for duplicate inquiries from the same email within 24 hours
        if (!string.IsNullOrWhiteSpace(createDto.Email))
        {
            var recentInquiries = await _repository.GetByEmailAsync(createDto.Email);
            var recentInquiry = recentInquiries.FirstOrDefault(i => 
                DateTime.UtcNow.Subtract(i.CreatedAtUtc).TotalHours < 24);

            if (recentInquiry != null)
            {
                errors.Add("An inquiry from this email address was already submitted within the last 24 hours.");
            }
        }

        // Business rule: Require at least one department
        if (createDto.Departments == null || !createDto.Departments.Any())
        {
            errors.Add("At least one department must be selected.");
        }

        return errors;
    }

    private async Task<List<string>> ValidateBusinessRulesForUpdate(Guid id, InquiryUpdateDto updateDto)
    {
        var errors = new List<string>();

        // Business rule: Cannot change email to one that has recent inquiries
        if (!string.IsNullOrWhiteSpace(updateDto.Email))
        {
            var recentInquiries = await _repository.GetByEmailAsync(updateDto.Email);
            var conflictingInquiry = recentInquiries.FirstOrDefault(i => 
                i.Id != id && DateTime.UtcNow.Subtract(i.CreatedAtUtc).TotalHours < 24);

            if (conflictingInquiry != null)
            {
                errors.Add("Cannot change email to one that has an inquiry within the last 24 hours.");
            }
        }

        // Business rule: Require at least one department
        if (updateDto.Departments == null || !updateDto.Departments.Any())
        {
            errors.Add("At least one department must be selected.");
        }

        return errors;
    }
}
