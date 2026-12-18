using System.ComponentModel.DataAnnotations;

namespace MeterInfoAPI.ValidationAttributes;

/// <summary>Checks that an optional date is today or earlier.</summary>
public class NotFutureDate : ValidationAttribute
{
    /// <summary>Compares the calendar date with the server’s local date.</summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>True for null or a DateTime on or before today.</returns>
    public override bool IsValid(object? value)
    {
        return value is null || (value is DateTime date && date.Date <= DateTime.Today);
    }
}