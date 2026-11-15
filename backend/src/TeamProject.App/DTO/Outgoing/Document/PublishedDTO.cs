namespace TeamProject.App.DTO.Outgoing.Document
{
    public class PublishedDTO
    {
        public DateTime PublishedAt { get; set; }

        public string PublisherName { get; set; } = null!;

        public string? PublisherRole { get; set; }

        public string? Comment { get; set; }
    }
}
