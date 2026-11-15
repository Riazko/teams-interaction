using Microsoft.CodeAnalysis;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Documents.Contract.Models
{
    [GenerateSerializer]
    public record FileDocument(
        [property: Id(0)] DocumentId Id,
        [property: Id(1)] string Title,
        [property: Id(2)] string? Description,
        [property: Id(3)] DateTime CreatedAt,
        [property: Id(4)] UserGuid CreatorId);
}
