using System.ComponentModel.DataAnnotations;
using MeterInfoAPI.ValidationAttributes;

namespace MeterInfoAPI.Models;

/// <summary>A meter and its current reading.</summary>
public class MeterInfo
{
    /// <summary>Server-assigned numeric identifier.</summary>
    /// <example>1</example>
    public int ID { get; set; }

    // [Required]
    // [RegularExpression(@"^MTR-[0-9]{6}$")]
    /// <summary>Required. Use MTR- followed by exactly six digits.</summary>
    /// <example>MTR-123456</example>
    public string? SerialNumber { get; set; }

    // [Required]
    // [MinLength(3)]
    /// <summary>Required. Use at least three characters.</summary>
    /// <example>Home Meter</example>
    public string? MeterName { get; set; }

    // [Range(0, 100000)]
    /// <summary>Current reading from 0 through 100000, inclusive. Commercial readings must exceed 100.</summary>
    /// <example>1250.50</example>
    public decimal Reading { get; set; }

    // [Required]
    /// <summary>Required. Use Domestic or Commercial (case-sensitive).</summary>
    /// <example>Domestic</example>
    public string? MeterType { get; set; }

    // [NotFutureDate]
    /// <summary>Optional installation date. It cannot be later than today on the server.</summary>
    /// <example>2025-01-15T00:00:00</example>
    public DateTime? InstallationDate { get; set; }

    // [EmailAddress]
    /// <summary>Optional contact email address.</summary>
    /// <example>sahil@example.com</example>
    public string? Email { get; set; }
}