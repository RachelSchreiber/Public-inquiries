using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Inquiries.Api.Models;

public class Inquiry
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    public string[] Departments { get; set; } = Array.Empty<string>();

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public Inquiry()
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
