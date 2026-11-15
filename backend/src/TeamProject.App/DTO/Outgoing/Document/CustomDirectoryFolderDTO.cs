namespace TeamProject.App.DTO.Outgoing.Document
{
    public class CustomDirectoryFolderDTO
    {
        public CustomDirectoryFolderDTO(FolderContentDTO content)
        {
            Content = content;
        }

        public FolderContentDTO Content { get; }

        public ParentDirectoryDTO Directory { get; set; } = null!;

        public bool CanCreate { get; set; }
    }
}
