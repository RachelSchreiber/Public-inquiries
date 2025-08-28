using Inquiries.Api.Models;
using Inquiries.Api.DTOs;

namespace Inquiries.Api.Extensions;

public static class InquiryMappingExtensions
{
    public static InquiryReadDto ToReadDto(this Inquiry inquiry)
    {
        return new InquiryReadDto
        {
            Id = inquiry.Id,
            Name = inquiry.Name,
            Phone = inquiry.Phone,
            Email = inquiry.Email,
            Departments = inquiry.Departments,
            Description = inquiry.Description,
            CreatedAtUtc = inquiry.CreatedAtUtc
        };
    }

    public static Inquiry ToEntity(this InquiryCreateDto createDto)
    {
        return new Inquiry
        {
            Name = createDto.Name,
            Phone = createDto.Phone,
            Email = createDto.Email,
            Departments = createDto.Departments,
            Description = createDto.Description
        };
    }

    public static void UpdateFromDto(this Inquiry inquiry, InquiryUpdateDto updateDto)
    {
        inquiry.Name = updateDto.Name;
        inquiry.Phone = updateDto.Phone;
        inquiry.Email = updateDto.Email;
        inquiry.Departments = updateDto.Departments;
        inquiry.Description = updateDto.Description;
    }
}
