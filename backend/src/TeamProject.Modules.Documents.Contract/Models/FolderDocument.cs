using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Documents.Contract.Models
{
    [GenerateSerializer]
    public record FolderDocument(
        [property: Id(0)] DocumentId Id,
        [property: Id(1)] string Title,
        [property: Id(2)] DateTime CreatedAt,
        [property: Id(3)] UserGuid CreatorId)
    {
        [Id(4)]
        public IReadOnlyCollection<FolderDocument> Folders { get; set; } = [];

        [Id(5)]
        public IReadOnlyCollection<FileDocument> Files { get; set; } = [];

        [Id(6)]
        public IReadOnlyCollection<LinkDocument> Links { get; set; } = [];
    };
}
