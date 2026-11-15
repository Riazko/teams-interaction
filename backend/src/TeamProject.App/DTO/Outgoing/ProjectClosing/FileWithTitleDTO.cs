namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public class FileWithTitleDTO
    {
        public FileWithTitleDTO(Guid fileId, bool isEditable, string? title = null)
        {
            Id = fileId;
            Title = title;
            Url = $"/api/v2/documents/{fileId}/download";
            IsEditable = isEditable;
        }

        public FileWithTitleDTO(Guid fileId, bool isEditable, string url, string? title = null)
        {
            Id = fileId;
            Title = title;
            Url = url;
            IsEditable = isEditable;
        }

        public Guid Id { get; }

        public string Url { get; }

        public string? Title { get; }

        public string? Type { get; set; }

        public bool IsEditable { get; set; }
    }
}
