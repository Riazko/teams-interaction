using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceStudent(UserGuid id, string fullname, string groupName)
    {
        [JsonPropertyName("id")]
        public UserGuid Id { get; } = id;

        [JsonPropertyName("fullname")]
        public string Fullname { get; } = fullname;

        [JsonPropertyName("group_name")]
        public string GroupName { get; } = groupName;

        [JsonPropertyName("competency_role")]
        public string? CompetencyBasedRole { get; set; }

        public IEnumerable<ExportProjectInstanceFeedbackForStudentDTO> Feedbacks { get; set; } = [];
    }
}
