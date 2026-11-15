using System.ComponentModel.DataAnnotations;

namespace TeamProject.App.DTO.Validation
{
    internal sealed class ValidateUrlAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return null;
            }

            if (Uri.TryCreate(Convert.ToString(value), UriKind.Absolute, out _))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage);
        }
    }
}
