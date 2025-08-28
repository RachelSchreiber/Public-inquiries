using Microsoft.EntityFrameworkCore;
using Inquiries.Api.Data;
using Inquiries.Api.Models;
using Inquiries.Api.Repositories;

namespace Inquiries.Tests;

public class InquiryRepositoryTests
{
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsInquiry()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };
        
        context.Inquiries.Add(inquiry);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(inquiry.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(inquiry.Id, result.Id);
        Assert.Equal("John Doe", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);

        // Act
        var result = await repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByEmailAsync_ExistingEmail_ReturnsInquiries()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry1 = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry 1"
        };
        var inquiry2 = new Inquiry
        {
            Name = "John Smith",
            Phone = "098-765-4321",
            Email = "john@example.com",
            Departments = new[] { "Marketing" },
            Description = "Test inquiry 2"
        };
        
        context.Inquiries.AddRange(inquiry1, inquiry2);
        await context.SaveChangesAsync();

        // Act
        var results = await repository.GetByEmailAsync("john@example.com");

        // Assert
        Assert.Equal(2, results.Count());
        Assert.All(results, r => Assert.Equal("john@example.com", r.Email));
    }

    [Fact]
    public async Task GetByDepartmentAsync_ExistingDepartment_ReturnsInquiries()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry1 = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales", "Marketing" },
            Description = "Test inquiry 1"
        };
        var inquiry2 = new Inquiry
        {
            Name = "Jane Smith",
            Phone = "098-765-4321",
            Email = "jane@example.com",
            Departments = new[] { "Support" },
            Description = "Test inquiry 2"
        };
        
        context.Inquiries.AddRange(inquiry1, inquiry2);
        await context.SaveChangesAsync();

        // Act
        var results = await repository.GetByDepartmentAsync("Sales");

        // Assert
        Assert.Single(results);
        Assert.Contains("Sales", results.First().Departments);
    }

    [Fact]
    public async Task AddAsync_ValidInquiry_AddsAndReturnsInquiry()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };

        // Act
        var result = await repository.AddAsync(inquiry);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(inquiry.Id, result.Id);
        
        // Verify it's actually in the database
        var savedInquiry = await context.Inquiries.FindAsync(inquiry.Id);
        Assert.NotNull(savedInquiry);
    }

    [Fact]
    public async Task UpdateAsync_ExistingInquiry_UpdatesAndReturnsInquiry()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };
        
        context.Inquiries.Add(inquiry);
        await context.SaveChangesAsync();
        
        // Modify the inquiry
        inquiry.Name = "John Updated";
        inquiry.Description = "Updated description";

        // Act
        var result = await repository.UpdateAsync(inquiry);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("John Updated", result.Name);
        Assert.Equal("Updated description", result.Description);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_DeletesAndReturnsTrue()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };
        
        context.Inquiries.Add(inquiry);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.DeleteAsync(inquiry.Id);

        // Assert
        Assert.True(result);
        
        // Verify it's actually deleted
        var deletedInquiry = await context.Inquiries.FindAsync(inquiry.Id);
        Assert.Null(deletedInquiry);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);

        // Act
        var result = await repository.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task ExistsAsync_ExistingId_ReturnsTrue()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiry = new Inquiry
        {
            Name = "John Doe",
            Phone = "123-456-7890",
            Email = "john@example.com",
            Departments = new[] { "Sales" },
            Description = "Test inquiry"
        };
        
        context.Inquiries.Add(inquiry);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.ExistsAsync(inquiry.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsAsync_NonExistingId_ReturnsFalse()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);

        // Act
        var result = await repository.ExistsAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CountAsync_WithInquiries_ReturnsCorrectCount()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var repository = new InquiryRepository(context);
        var inquiries = new[]
        {
            new Inquiry { Name = "John Doe", Phone = "123", Email = "john@example.com", Departments = new[] { "Sales" }, Description = "Test 1" },
            new Inquiry { Name = "Jane Smith", Phone = "456", Email = "jane@example.com", Departments = new[] { "Marketing" }, Description = "Test 2" },
            new Inquiry { Name = "Bob Johnson", Phone = "789", Email = "bob@example.com", Departments = new[] { "Support" }, Description = "Test 3" }
        };
        
        context.Inquiries.AddRange(inquiries);
        await context.SaveChangesAsync();

        // Act
        var count = await repository.CountAsync();

        // Assert
        Assert.Equal(3, count);
    }
}
