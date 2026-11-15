namespace TeamProject.App.DTO.Outgoing.Document
{
    /// <summary>
    /// Содержимое папки "Результаты итерации"
    /// </summary>
    public class RootFolderDTO
    {
        public RootFolderDTO(FolderContentDTO content)
        {
            Content = content;
        }

        public FolderContentDTO Content { get; }

        public bool CanCreate { get; set; }
    }
}
