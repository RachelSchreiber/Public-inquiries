using Moq;
using Inquiries.Api.Models;
using Inquiries.Api.DTOs;
using Inquiries.Api.Services;
using Inquiries.Api.Repositories;

namespace Inquiries.Tests;

public class InquiryServiceTests
{
    private readonly Mock<IInquiryRepository> _mockRepository;
    private readonly InquiryService _service;

    public InquiryServiceTests()
    {
        _mockRepository = new Mock<IInquiryRepository>();
        _service = new InquiryService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsInquiryReadDto()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var inquiry = new Inquiry
        {
            Id = inquiryId,
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry",
            CreatedAtUtc = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByIdAsync(inquiryId))
                      .ReturnsAsync(inquiry);

        // Act
        var result = await _service.GetByIdAsync(inquiryId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(inquiryId, result.Id);
        Assert.Equal("John Doe", result.Name);
        Assert.Equal("john@example.com", result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        _mockRepository.Setup(r => r.GetByIdAsync(inquiryId))
                      .ReturnsAsync((Inquiry?)null);

        // Act
        var result = await _service.GetByIdAsync(inquiryId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidDto_ReturnsSuccessResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        var createdInquiry = new Inquiry
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            Phone = createDto.Phone,
            Email = createDto.Email,
            Departments = createDto.Departments,
            Description = createDto.Description,
            CreatedAtUtc = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(createDto.Email))
                      .ReturnsAsync(new List<Inquiry>());

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Inquiry>()))
                      .ReturnsAsync(createdInquiry);

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("John Doe", result.Data.Name);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task CreateAsync_InvalidEmail_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "invalid-email", // Invalid email format
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task CreateAsync_InvalidDepartment_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "InvalidDepartment" }, // Invalid department
            Description = "Test inquiry"
        };

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains(result.Errors, e => e.Contains("Invalid departments"));
    }

    [Fact]
    public async Task CreateAsync_NoDepartments_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = Array.Empty<string>(), // No departments
            Description = "Test inquiry"
        };

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains(result.Errors, e => e.Contains("At least one department must be selected"));
    }

    [Fact]
    public async Task CreateAsync_RecentInquiryFromSameEmail_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        var recentInquiry = new Inquiry
        {
            Id = Guid.NewGuid(),
            Email = "john@example.com",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-1) // 1 hour ago
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(createDto.Email))
                      .ReturnsAsync(new List<Inquiry> { recentInquiry });

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains(result.Errors, e => e.Contains("already submitted within the last 24 hours"));
    }

    [Fact]
    public async Task UpdateAsync_ValidUpdate_ReturnsSuccessResult()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var updateDto = new InquiryUpdateDto
        {
            Name = "John Updated",
            Phone = "123-456-7890",
            Email = "john.updated@example.com",
            Departments = new[] { "Marketing" },
            Description = "Updated description"
        };

        var existingInquiry = new Inquiry
        {
            Id = inquiryId,
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Original description",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        var updatedInquiry = new Inquiry
        {
            Id = inquiryId,
            Name = updateDto.Name,
            Phone = updateDto.Phone,
            Email = updateDto.Email,
            Departments = updateDto.Departments,
            Description = updateDto.Description,
            CreatedAtUtc = existingInquiry.CreatedAtUtc
        };

        _mockRepository.Setup(r => r.GetByIdAsync(inquiryId))
                      .ReturnsAsync(existingInquiry);

        _mockRepository.Setup(r => r.GetByEmailAsync(updateDto.Email))
                      .ReturnsAsync(new List<Inquiry>());

        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Inquiry>()))
                      .ReturnsAsync(updatedInquiry);

        // Act
        var result = await _service.UpdateAsync(inquiryId, updateDto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("John Updated", result.Data.Name);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingInquiry_ReturnsFailureResult()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var updateDto = new InquiryUpdateDto
        {
            Name = "John Updated",
            Phone = "123-456-7890",
            Email = "john.updated@example.com",
            Departments = new[] { "Marketing" },
            Description = "Updated description"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(inquiryId))
                      .ReturnsAsync((Inquiry?)null);

        // Act
        var result = await _service.UpdateAsync(inquiryId, updateDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains(result.Errors, e => e.Contains("Inquiry not found"));
    }

    [Fact]
    public async Task DeleteAsync_ExistingInquiry_ReturnsSuccessResult()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();

        _mockRepository.Setup(r => r.ExistsAsync(inquiryId))
                      .ReturnsAsync(true);

        _mockRepository.Setup(r => r.DeleteAsync(inquiryId))
                      .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(inquiryId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingInquiry_ReturnsFailureResult()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();

        _mockRepository.Setup(r => r.ExistsAsync(inquiryId))
                      .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteAsync(inquiryId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Contains("Inquiry not found"));
    }

    [Fact]
    public async Task GetByEmailAsync_ValidEmail_ReturnsInquiries()
    {
        // Arrange
        var email = "john@example.com";
        var inquiries = new List<Inquiry>
        {
            new Inquiry
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
                Email = email,
                Phone = "123-456-7890",
                Departments = new[] { "Sales" },
                Description = "Test inquiry 1",
                CreatedAtUtc = DateTime.UtcNow
            }
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(email))
                      .ReturnsAsync(inquiries);

        // Act
        var result = await _service.GetByEmailAsync(email);

        // Assert
        Assert.Single(result);
        Assert.Equal(email, result.First().Email);
    }

    [Fact]
    public async Task GetByDepartmentAsync_ValidDepartment_ReturnsInquiries()
    {
        // Arrange
        var department = "Sales";
        var inquiries = new List<Inquiry>
        {
            new Inquiry
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
                Email = "john@example.com",
                Phone = "123-456-7890",
                Departments = new[] { department },
                Description = "Test inquiry 1",
                CreatedAtUtc = DateTime.UtcNow
            }
        };

        _mockRepository.Setup(r => r.GetByDepartmentAsync(department))
                      .ReturnsAsync(inquiries);

        // Act
        var result = await _service.GetByDepartmentAsync(department);

        // Assert
        Assert.Single(result);
        Assert.Contains(department, result.First().Departments);
    }

    [Fact]
    public async Task CreateAsync_ValidDto_SetsIdAndCreatedAtUtc()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        var capturedInquiry = new Inquiry();
        var beforeCreate = DateTime.UtcNow;

        _mockRepository.Setup(r => r.GetByEmailAsync(createDto.Email))
                      .ReturnsAsync(new List<Inquiry>());

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Inquiry>()))
                      .Callback<Inquiry>(inquiry => 
                      {
                          capturedInquiry = inquiry;
                          // Simulate the repository setting the Id and CreatedAtUtc
                          inquiry.Id = Guid.NewGuid();
                          inquiry.CreatedAtUtc = DateTime.UtcNow;
                      })
                      .ReturnsAsync((Inquiry inquiry) => inquiry);

        // Act
        var result = await _service.CreateAsync(createDto);
        var afterCreate = DateTime.UtcNow;

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.NotEqual(Guid.Empty, capturedInquiry.Id);
        Assert.True(capturedInquiry.CreatedAtUtc >= beforeCreate);
        Assert.True(capturedInquiry.CreatedAtUtc <= afterCreate);
        Assert.Equal(capturedInquiry.Id, result.Data.Id);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Name field is required", result.Errors.FirstOrDefault() ?? "");
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task CreateAsync_EmptyPhone_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Phone field is required", result.Errors.FirstOrDefault() ?? "");
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task CreateAsync_EmptyDescription_ReturnsFailureResult()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = ""
        };

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Description field is required", result.Errors.FirstOrDefault() ?? "");
        Assert.Null(result.Data);
    }
}
