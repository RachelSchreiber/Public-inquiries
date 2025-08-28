using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Inquiries.Api.Controllers;
using Inquiries.Api.Services;
using Inquiries.Api.DTOs;

namespace Inquiries.Tests;

public class InquiriesControllerTests
{
    private readonly Mock<IInquiryService> _mockService;
    private readonly Mock<ILogger<InquiriesController>> _mockLogger;
    private readonly InquiriesController _controller;

    public InquiriesControllerTests()
    {
        _mockService = new Mock<IInquiryService>();
        _mockLogger = new Mock<ILogger<InquiriesController>>();
        _controller = new InquiriesController(_mockService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetInquiries_ValidParameters_ReturnsOkWithPagedResult()
    {
        // Arrange
        var queryParameters = new InquiryQueryParameters { Page = 1, PageSize = 10 };
        var pagedResult = new PagedResult<InquiryReadDto>
        {
            Items = new List<InquiryReadDto>
            {
                new InquiryReadDto
                {
                    Id = Guid.NewGuid(),
                    Name = "John Doe",
                    Email = "john@example.com",
                    Phone = "123-456-7890",
                    Departments = new[] { "Sales" },
                    Description = "Test inquiry",
                    CreatedAtUtc = DateTime.UtcNow
                }
            },
            TotalCount = 1,
            Page = 1,
            PageSize = 10
        };

        _mockService.Setup(s => s.GetPagedAsync(queryParameters))
                   .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetInquiries(queryParameters);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedResult = Assert.IsType<PagedResult<InquiryReadDto>>(okResult.Value);
        Assert.Equal(1, returnedResult.TotalCount);
        Assert.Single(returnedResult.Items);
    }

    [Fact]
    public async Task GetInquiry_ValidId_ReturnsOkWithInquiry()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var inquiry = new InquiryReadDto
        {
            Id = inquiryId,
            Name = "John Doe",
            Email = "john@example.com",
            Phone = "123-456-7890",
            Departments = new[] { "Sales" },
            Description = "Test inquiry",
            CreatedAtUtc = DateTime.UtcNow
        };

        _mockService.Setup(s => s.GetByIdAsync(inquiryId))
                   .ReturnsAsync(inquiry);

        // Act
        var result = await _controller.GetInquiry(inquiryId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedInquiry = Assert.IsType<InquiryReadDto>(okResult.Value);
        Assert.Equal(inquiryId, returnedInquiry.Id);
    }

    [Fact]
    public async Task GetInquiry_EmptyId_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.GetInquiry(Guid.Empty);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var objectResult = Assert.IsType<ObjectResult>(badRequestResult.Value);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task GetInquiry_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        _mockService.Setup(s => s.GetByIdAsync(inquiryId))
                   .ReturnsAsync((InquiryReadDto?)null);

        // Act
        var result = await _controller.GetInquiry(inquiryId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        var objectResult = Assert.IsType<ObjectResult>(notFoundResult.Value);
        Assert.Equal(404, objectResult.StatusCode);
    }

    [Fact]
    public async Task CreateInquiry_ValidDto_ReturnsCreatedAtAction()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Email = "john@example.com",
            Phone = "123-456-7890",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        var createdInquiry = new InquiryReadDto
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            Email = createDto.Email,
            Phone = createDto.Phone,
            Departments = createDto.Departments,
            Description = createDto.Description,
            CreatedAtUtc = DateTime.UtcNow
        };

        var serviceResult = ServiceResult<InquiryReadDto>.Success(createdInquiry);
        _mockService.Setup(s => s.CreateAsync(createDto))
                   .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.CreateInquiry(createDto);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedInquiry = Assert.IsType<InquiryReadDto>(createdAtActionResult.Value);
        Assert.Equal(createdInquiry.Id, returnedInquiry.Id);
    }

    [Fact]
    public async Task CreateInquiry_ServiceFailure_ReturnsBadRequest()
    {
        // Arrange
        var createDto = new InquiryCreateDto
        {
            Name = "John Doe",
            Email = "invalid-email", // Invalid email
            Phone = "123-456-7890",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        var serviceResult = ServiceResult<InquiryReadDto>.Failure("Invalid email format");
        _mockService.Setup(s => s.CreateAsync(createDto))
                   .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.CreateInquiry(createDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var objectResult = Assert.IsType<ObjectResult>(badRequestResult.Value);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task UpdateInquiry_ValidUpdate_ReturnsOkWithUpdatedInquiry()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var updateDto = new InquiryUpdateDto
        {
            Name = "John Updated",
            Email = "john.updated@example.com",
            Phone = "123-456-7890",
            Departments = new[] { "Marketing" },
            Description = "Updated description"
        };

        var updatedInquiry = new InquiryReadDto
        {
            Id = inquiryId,
            Name = updateDto.Name,
            Email = updateDto.Email,
            Phone = updateDto.Phone,
            Departments = updateDto.Departments,
            Description = updateDto.Description,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        var serviceResult = ServiceResult<InquiryReadDto>.Success(updatedInquiry);
        _mockService.Setup(s => s.UpdateAsync(inquiryId, updateDto))
                   .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateInquiry(inquiryId, updateDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedInquiry = Assert.IsType<InquiryReadDto>(okResult.Value);
        Assert.Equal("John Updated", returnedInquiry.Name);
    }

    [Fact]
    public async Task UpdateInquiry_EmptyId_ReturnsBadRequest()
    {
        // Arrange
        var updateDto = new InquiryUpdateDto
        {
            Name = "John Updated",
            Email = "john@example.com",
            Phone = "123-456-7890",
            Departments = new[] { "Sales" },
            Description = "Updated description"
        };

        // Act
        var result = await _controller.UpdateInquiry(Guid.Empty, updateDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var objectResult = Assert.IsType<ObjectResult>(badRequestResult.Value);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task UpdateInquiry_NonExistingInquiry_ReturnsNotFound()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var updateDto = new InquiryUpdateDto
        {
            Name = "John Updated",
            Email = "john@example.com",
            Phone = "123-456-7890",
            Departments = new[] { "Sales" },
            Description = "Updated description"
        };

        var serviceResult = ServiceResult<InquiryReadDto>.Failure("Inquiry not found");
        _mockService.Setup(s => s.UpdateAsync(inquiryId, updateDto))
                   .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateInquiry(inquiryId, updateDto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        var objectResult = Assert.IsType<ObjectResult>(notFoundResult.Value);
        Assert.Equal(404, objectResult.StatusCode);
    }

    [Fact]
    public async Task DeleteInquiry_ValidId_ReturnsNoContent()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var serviceResult = ServiceResult<bool>.Success(true);
        _mockService.Setup(s => s.DeleteAsync(inquiryId))
                   .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.DeleteInquiry(inquiryId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteInquiry_EmptyId_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.DeleteInquiry(Guid.Empty);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var objectResult = Assert.IsType<ObjectResult>(badRequestResult.Value);
        Assert.Equal(400, objectResult.StatusCode);
    }

    [Fact]
    public async Task DeleteInquiry_NonExistingInquiry_ReturnsNotFound()
    {
        // Arrange
        var inquiryId = Guid.NewGuid();
        var serviceResult = ServiceResult<bool>.Failure("Inquiry not found");
        _mockService.Setup(s => s.DeleteAsync(inquiryId))
                   .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.DeleteInquiry(inquiryId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var objectResult = Assert.IsType<ObjectResult>(notFoundResult.Value);
        Assert.Equal(404, objectResult.StatusCode);
    }
}
