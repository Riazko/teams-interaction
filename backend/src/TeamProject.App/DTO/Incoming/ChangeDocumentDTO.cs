using TeamProject.App.DTO.Validation;

namespace TeamProject.App.DTO.Incoming
{
    public class ChangeDocumentDTO
    {
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [ValidateUrl(ErrorMessage = "Некорректный формат URL")]
        public string? Link { get; set; }
    }
}
