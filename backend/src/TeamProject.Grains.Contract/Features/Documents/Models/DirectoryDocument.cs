namespace TeamProject.Grains.Contract.Features.Documents.Models
{
    /// <summary>
    /// Папка виртуальной файловой системы
    /// </summary>
    [GenerateSerializer]
    public class DirectoryDocument
    {
        [Id(0)]
        public Guid Id { get; set; }
        
        [Id(1)]
        public Guid? ParentId { get; set; }

        [Id(2)]
        public string Title { get; set; } = string.Empty;

        [Id(3)]
        public string? Description { get; set; }

        [Id(4)]
        public List<string> ChildDirIds { get; set; } = [];
        
        [Id(5)]
        public List<FileDocument> Files { get; set; } = [];
    }
}
