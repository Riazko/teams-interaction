namespace TeamProject.App.DTO.Outgoing.IterationGrades
{
    public class IterationGradesGradeDTO
    {
        public IterationGradesGradeDTO(short score, string? comment)
        {
            Score = score;
            Comment = comment;
        }

        public short Score { get; }

        public string? Comment { get; }
    }
}
