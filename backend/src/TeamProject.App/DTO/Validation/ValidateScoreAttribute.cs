using System.ComponentModel.DataAnnotations;

namespace TeamProject.App.DTO.Validation
{
    /// <summary>
    /// Проверка оценки: допустимое значение либо null, либо число от 0 до 100 включительно
    /// </summary>
    internal sealed class ValidateScoreAttribute : ValidationAttribute
    {
        private const string DEFAULT_ERROR_MESSAGE = "Оценка должна быть в диапазоне от 0 до 100 баллов включительно";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is short score)
            {
                if (score < 0 || 100 < score)
                {
                    return new ValidationResult(ErrorMessage ?? DEFAULT_ERROR_MESSAGE);
                }
            }

            return ValidationResult.Success;
        }
    }
}
