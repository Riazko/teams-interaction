using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Documents.Contract.Models
{
    [GenerateSerializer]
    public record LinkDocument(
        [property: Id(0)] DocumentId Id,
        [property: Id(1)] Uri Link,
        [property: Id(2)] string Title,
        [property: Id(3)] string? Description,
        [property: Id(4)] DateTime CreatedAt,
        [property: Id(5)] UserGuid CreatorId);
}
