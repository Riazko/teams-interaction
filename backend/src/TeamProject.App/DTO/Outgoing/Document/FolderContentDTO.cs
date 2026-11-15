namespace TeamProject.App.DTO.Outgoing.Document
{
    /// <summary>
    /// Содержимое любой папки - и обычной, и привязанной к итерации либо проекту в целом
    /// </summary>
    public class FolderContentDTO
    {
        public FolderContentDTO(IEnumerable<ChildDirectoryDTO> directories, IEnumerable<ChildDocumentDTO> documents)
        {
            Directories = directories;
            Documents = documents;
        }

        public IEnumerable<ChildDirectoryDTO> Directories { get; }

        public IEnumerable<ChildDocumentDTO> Documents { get; }
    }
}
