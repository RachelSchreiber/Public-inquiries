using Microsoft.EntityFrameworkCore;
using Inquiries.Api.Data;
using Inquiries.Api.Models;

namespace Inquiries.Tests;

public class AppDbContextTests
{
    [Fact]
    public async Task AppDbContext_CanSaveAndRetrieveInquiryWithDepartments()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var departments = new[] { "Sales", "Marketing", "Support" };
        var inquiry = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john.doe@example.com",
            Departments = departments,
            Description = "This is a test inquiry for multiple departments."
        };

        // Act & Assert
        using (var context = new AppDbContext(options))
        {
            // Save the inquiry
            context.Inquiries.Add(inquiry);
            await context.SaveChangesAsync();
        }

        using (var context = new AppDbContext(options))
        {
            // Retrieve the inquiry
            var savedInquiry = await context.Inquiries.FirstOrDefaultAsync();

            // Assert
            Assert.NotNull(savedInquiry);
            Assert.Equal("John Doe", savedInquiry.Name);
            Assert.Equal("123-456-7890", savedInquiry.Phone);
            Assert.Equal("john.doe@example.com", savedInquiry.Email);
            Assert.Equal("This is a test inquiry for multiple departments.", savedInquiry.Description);
            
            // Verify departments array is correctly serialized/deserialized
            Assert.NotNull(savedInquiry.Departments);
            Assert.Equal(3, savedInquiry.Departments.Length);
            Assert.Contains("Sales", savedInquiry.Departments);
            Assert.Contains("Marketing", savedInquiry.Departments);
            Assert.Contains("Support", savedInquiry.Departments);
            
            // Verify the order is preserved
            Assert.Equal(departments, savedInquiry.Departments);
        }
    }

    [Fact]
    public async Task AppDbContext_CanHandleEmptyDepartmentsArray()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var inquiry = new Inquiry
        {
            Name = "Jane Smith",
            Phone = "098-765-4321",
            Email = "jane.smith@example.com",
            Departments = Array.Empty<string>(),
            Description = "This is a test inquiry with no departments."
        };

        // Act & Assert
        using (var context = new AppDbContext(options))
        {
            context.Inquiries.Add(inquiry);
            await context.SaveChangesAsync();
        }

        using (var context = new AppDbContext(options))
        {
            var savedInquiry = await context.Inquiries.FirstOrDefaultAsync();

            Assert.NotNull(savedInquiry);
            Assert.NotNull(savedInquiry.Departments);
            Assert.Empty(savedInquiry.Departments);
        }
    }
}
