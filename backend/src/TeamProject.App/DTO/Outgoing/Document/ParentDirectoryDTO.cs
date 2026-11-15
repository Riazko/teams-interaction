using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.App.DTO.Outgoing.Document
{
    public class ParentDirectoryDTO
    {
        public ParentDirectoryDTO(DocumentId id, string title, DocumentId? parentId)
        {
            Id = id;
            Title = title;
            ParentId = parentId;
        }

        public DocumentId Id { get; }

        public DocumentId? ParentId { get; }

        public string Title { get; }
    }
}
