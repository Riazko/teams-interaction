using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceTaskDTO(TaskId id, string title, DateOnly? deadline)
    {
        [JsonPropertyName("id")]
        public TaskId Id { get; } = id;

        [JsonPropertyName("title")]
        public string Title { get; } = title;

        [JsonPropertyName("deadline")]
        public DateOnly? Deadline { get; } = deadline;
    }
}
