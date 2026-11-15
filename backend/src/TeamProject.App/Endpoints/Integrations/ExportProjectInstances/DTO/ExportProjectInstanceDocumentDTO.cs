using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceDocumentDTO(DocumentId id, string title, string filename, bool isDir, DocumentId? parentId, string? link)
    {
        [JsonPropertyName("id")]
        public DocumentId Id { get; } = id;

        [JsonPropertyName("isDir")]
        public bool IsDir { get; } = isDir;

        [JsonPropertyName("title")]
        public string Title { get; } = title;

        [JsonPropertyName("filename")]
        public string Filename { get; } = filename;

        [JsonPropertyName("parent")]
        public DocumentId? ParentId { get; } = parentId;

        [JsonPropertyName("link")]
        public string? Link { get; } = link;
    }
}
