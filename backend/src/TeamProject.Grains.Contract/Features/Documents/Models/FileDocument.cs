namespace TeamProject.Grains.Contract.Features.Documents.Models
{
    /// <summary>
    /// Файл виртуальной файловой системы
    /// </summary>
    [GenerateSerializer]
    public class FileDocument
    {
        [Id(0)]
        public Guid Id { get; set; }
        
        [Id(1)]
        public string Title { get; set; } = string.Empty;
        
        [Id(2)]
        public string? Description { get; set; }
        
        [Id(3)]
        public string FileName { get; set; } = string.Empty;
        
        [Id(4)]
        public long SizeInBytes { get; set; }
        
        [Id(5)]
        public string StoragePath { get; set; } = string.Empty;
        
        [Id(6)]
        public DateTime CreatedAt { get; set; }
    }
}
