using Microsoft.EntityFrameworkCore;
using Inquiries.Api.Data;
using Inquiries.Api.Models;

namespace Inquiries.Api.Data;

public static class DataSeeder
{
    public static async Task SeedDataAsync(AppDbContext context)
    {
        if (await context.Inquiries.AnyAsync())
        {
            return; // Data already seeded
        }

        var inquiries = new List<Inquiry>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
                Phone = "123-456-7890",
                Email = "john.doe@example.com",
                Departments = new[] { "Sales" },
                Description = "Interested in your products",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-5) // 5 days ago
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Jane Smith",
                Phone = "987-654-3210",
                Email = "jane.smith@example.com",
                Departments = new[] { "Support" },
                Description = "Need help with technical issue",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3) // 3 days ago
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Bob Johnson",
                Phone = "555-123-4567",
                Email = "bob.johnson@example.com",
                Departments = new[] { "Sales", "Marketing" },
                Description = "Partnership inquiry",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-10) // 10 days ago
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Alice Brown",
                Phone = "444-555-6666",
                Email = "alice.brown@example.com",
                Departments = new[] { "HR" },
                Description = "Job application follow-up",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1) // 1 day ago
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Charlie Wilson",
                Phone = "777-888-9999",
                Email = "charlie.wilson@example.com",
                Departments = new[] { "Finance" },
                Description = "Billing inquiry",
                CreatedAtUtc = DateTime.UtcNow.AddMonths(-1).AddDays(-2) // Last month
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Diana Lee",
                Phone = "666-777-8888",
                Email = "diana.lee@example.com",
                Departments = new[] { "Support" },
                Description = "Product return request",
                CreatedAtUtc = DateTime.UtcNow.AddMonths(-1).AddDays(-5) // Last month
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Eva Martinez",
                Phone = "333-444-5555",
                Email = "eva.martinez@example.com",
                Departments = new[] { "Sales" },
                Description = "Bulk order inquiry",
                CreatedAtUtc = DateTime.UtcNow.AddYears(-1).AddDays(-3) // Last year same month
            }
        };

        context.Inquiries.AddRange(inquiries);
        await context.SaveChangesAsync();
    }
}
