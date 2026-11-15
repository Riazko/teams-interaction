using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstanceDTO(InstanceId instanceId, InstanceNumber instanceNumber)
    {
        [JsonPropertyName("instance_id")]
        public InstanceId InstanceId { get; } = instanceId;

        [JsonPropertyName("instance_number")]
        public InstanceNumber InstanceNumber { get; } = instanceNumber;

        [JsonPropertyName("creator")]
        public ExportProjectInstancePersonDTO? Creator { get; set; }

        [JsonPropertyName("curator")]
        public ExportProjectInstancePersonDTO? Curator { get; set; } = null;

        [JsonPropertyName("iterations")]
        public IEnumerable<ExportProjectInstanceIterationDTO> Iterations { get; set; } = [];

        [JsonPropertyName("members")]
        public IEnumerable<ExportProjectInstanceStudent> Students { get; set; } = [];

        [JsonPropertyName("team_head")]
        public ExportProjectInstanceStudent? TeamLeader { get; set; }

        [JsonPropertyName("team_comment")]
        public string? TeamComment
        {
            get => Published?.Comment;
        }

        [JsonPropertyName("publish_results")]
        public ExportProjectInstancePublishedDTO? Published { get; set; }

        [JsonPropertyName("on_approval")]
        public bool OnApproval { get; set; }

        [JsonPropertyName("customer_approval_result")]
        public bool? CustomerApprovalResult { get; set; }

        [JsonPropertyName("feedbacks")]
        public IEnumerable<ExportProjectInstanceFeedbackForTeamDTO> FeedbacksForTeam { get; set; } = [];
    }
}
