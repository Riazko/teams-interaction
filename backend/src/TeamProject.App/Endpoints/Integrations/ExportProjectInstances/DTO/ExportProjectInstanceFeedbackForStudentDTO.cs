using System.Text.Json.Serialization;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceFeedbackForStudentDTO(string authorName, string authorRole)
    {
        [JsonPropertyName("author_name")]
        public string AuthorName { get; } = authorName;

        [JsonPropertyName("author_role")]
        public string AuthorRole { get; } = authorRole;

        public int? Stars { get; set; }

        public string? Feedback { get; set; }

        [JsonPropertyName("employment_potential")]
        public int EmploymentPotential { get; set; }
    }
}
