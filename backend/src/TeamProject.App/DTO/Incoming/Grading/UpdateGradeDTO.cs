using System.ComponentModel.DataAnnotations;
using TeamProject.App.Constants;

namespace TeamProject.App.DTO.Incoming.Grading
{
    public class UpdateGradeDTO : IValidatableObject
    {
        public short? Score { get; set; }

        [StringLength(255, ErrorMessage = "Максимальная длина комментария 255 символов")]
        public string? Comment { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Score.HasValue && (Score.Value < 0 || 100 < Score.Value))
            {
                yield return new ValidationResult(ValidationMessage.INCORRECT_VALUE, [nameof(Score)]);
            }

            if (!string.IsNullOrEmpty(Comment) && (255 < Comment.Length))
            {
                yield return new ValidationResult("Максимальная длина комментария 255 символов", [nameof(Comment)]);
            }
        }
    }
}
