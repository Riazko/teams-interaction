namespace TeamProject.App.DTO.Outgoing.GradingResult
{
    public class GradingResultCuratorDTO
    {
        public GradingResultCuratorDTO(string fullname, IEnumerable<double> iterationScores, double totalScore, short finalScore)
        {
            Fullname = fullname;
            IterationScores = iterationScores;
            TotalScore = totalScore;
            FinalScore = finalScore;
        }

        public string Fullname { get; }

        public IEnumerable<double> IterationScores { get; }

        public double TotalScore { get; }

        public short FinalScore { get; }
    }
}
