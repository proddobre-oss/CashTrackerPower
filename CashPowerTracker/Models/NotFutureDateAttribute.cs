using System.ComponentModel.DataAnnotations;

namespace CashPowerTracker.Models
{
    // Validation rule: the date cannot be after today.
    public class NotFutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is DateTime date && date.Date > DateTime.Today)
            {
                return new ValidationResult($"{context.DisplayName} cannot be in the future.");
            }
            return ValidationResult.Success;
        }
    }
}
