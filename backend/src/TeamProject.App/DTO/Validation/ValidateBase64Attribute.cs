using System.Buffers.Text;
using System.ComponentModel.DataAnnotations;

namespace TeamProject.App.DTO.Validation
{
    /// <summary>
    /// Проверка строки на то, что ее содержимое закодировано в Base64 формате
    /// </summary>
    internal sealed class ValidateBase64Attribute : ValidationAttribute
    {
        private const string DEFAULT_ERROR_MESSAGE = "Поле должно содержать строку в формате Base64";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult(ErrorMessage ?? DEFAULT_ERROR_MESSAGE);
            }

            if (!Base64.IsValid(value.ToString()))
            {
                return new ValidationResult(ErrorMessage ?? DEFAULT_ERROR_MESSAGE);
            }

            return ValidationResult.Success;
        }
    }
}
