namespace TeamProject.App.DTO.Outgoing.Document
{
    public class IterationFolderDTO
    {
        public IterationFolderDTO(FolderContentDTO content)
        {
            Content = content;
        }

        public FolderContentDTO Content { get; }

        public bool CanCreate { get; set; }

        public bool CanPublish { get; set; }

        public bool CanUnPublish { get; set; }

        public bool IsPublished { get; set; }

        public PublishedDTO? Published { get; set; }
    }
}
