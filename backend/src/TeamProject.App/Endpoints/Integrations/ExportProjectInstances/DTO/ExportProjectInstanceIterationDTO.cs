using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceIterationDTO(IterationId id, string title, string? description, DateRange dateRange)
    {
        [JsonPropertyName("id")]
        public IterationId Id { get; } = id;

        [JsonPropertyName("title")]
        public string Title { get; } = title;

        [JsonPropertyName("description")]
        public string? Description { get; } = description;

        [JsonPropertyName("date_begin")]
        public DateOnly Beginning { get; } = dateRange.Beginning;

        [JsonPropertyName("date_end")]
        public DateOnly Ending { get; } = dateRange.Ending;

        [JsonPropertyName("publish_results")]
        public ExportProjectInstancePublishedDTO? Published { get; set; }

        [JsonPropertyName("tasks")]
        public IEnumerable<ExportProjectInstanceTaskDTO> Tasks { get; set; } = null!;

        [JsonPropertyName("comments")]
        public IEnumerable<ExportProjectInstanceFeedbackDTO> Comments { get; set; } = null!;
    }
}
