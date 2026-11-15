using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.App.DTO.Outgoing.GradingResult
{
    public class GradingResultIterationDTO
    {
        public GradingResultIterationDTO(IterationId id, string status)
        {
            Id = id;
            Status = status;
        }

        public IterationId Id { get; }

        public string Status { get; }
    }
}
