using System.Text.Json.Serialization;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceFeedbackDTO(int id, string comment, DateTime date, string authorName, string authorRole)
    {
        [JsonPropertyName("id")]
        public int Id { get; } = id;

        [JsonPropertyName("text")]
        public string Comment { get; } = comment;

        [JsonPropertyName("date")]
        public DateTime Date { get; } = date;

        [JsonPropertyName("author")]
        public string AuthorName { get; } = authorName;

        [JsonPropertyName("role")]
        public string AuthorRole { get; } = authorRole;
    }
}
