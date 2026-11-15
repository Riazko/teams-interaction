namespace TeamProject.App.DTO.Outgoing.GradingResult
{
    public class GradingResultDTO
    {
        public GradingResultDTO(
            GradingResultStatusDTO status,
            short? expertsScore,
            IEnumerable<GradingResultIterationDTO> iterations,
            IEnumerable<GradingResultThematicGroup> thematicGroups)
        {
            Status = status;
            ExpertsScore = expertsScore;
            Iterations = iterations;
            ThematicGroups = thematicGroups;
        }

        public GradingResultStatusDTO Status { get; }

        public short? ExpertsScore { get; }

        public IEnumerable<GradingResultIterationDTO> Iterations { get; }

        public IEnumerable<GradingResultThematicGroup> ThematicGroups { get; }
    }
}
