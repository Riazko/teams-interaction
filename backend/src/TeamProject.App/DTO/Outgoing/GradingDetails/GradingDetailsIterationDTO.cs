using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.App.DTO.Outgoing.GradingDetails
{
    public class GradingDetailsIterationDTO
    {
        public GradingDetailsIterationDTO(IterationId id, string title, bool isEditable, GradingDetailsIterationScoresDTO scores)
        {
            Id = id;
            Title = title;
            IsEditable = isEditable;
            Scores = scores;
        }

        public IterationId Id { get; }

        public string Title { get; }

        public bool IsEditable { get; }

        public GradingDetailsIterationScoresDTO Scores { get; }
    }
}
