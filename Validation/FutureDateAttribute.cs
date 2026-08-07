using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Picklr.Validation
{
    // Custom validation attribute that requires a date in the future.
    // Implements IClientModelValidator so it also generates data-val-* attributes
    // for jQuery unobtrusive client-side validation. The server-side check in
    // IsValid() always runs, so validation is solid even if JavaScript is disabled.
    public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public FutureDateAttribute()
        {
            ErrorMessage = "Program date must be in the future.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // null is handled by [Required] — don't double-report
            if (value == null)
                return ValidationResult.Success;

            if (value is DateTime date)
            {
                // Must be strictly later than today (rejects yesterday and today)
                if (date.Date <= DateTime.Today)
                    return new ValidationResult(ErrorMessage);
            }
            else if (value is string str && DateTime.TryParse(str, out var parsed))
            {
                if (parsed.Date <= DateTime.Today)
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }

        // Generates the data-val-futuredate attribute + message so the
        // client-side adapter in future-date.js can run before submit.
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-futuredate"] = ErrorMessage ?? "Program date must be in the future.";
        }
    }
}