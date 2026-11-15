using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.DTO.Outgoing.GradingResult
{
    public class GradingResultStudentDTO(StudentId id, string fullname, IEnumerable<StudentIterationResult> iterationScores, double totalScore, double coefficient, short finalScore)
    {
        public StudentId Id { get; } = id;

        public string Fullname { get; } = fullname;

        public IEnumerable<StudentIterationResult> IterationScores { get; } = iterationScores;

        public string TotalScore { get; } = ((float)Math.Round(totalScore, 2, MidpointRounding.AwayFromZero)).ToString();

        public string Coefficient { get; } = ((float)Math.Round(coefficient, 2, MidpointRounding.AwayFromZero)).ToString();

        public short? ExpertsScore { get; private set; }

        public short FinalScore { get; } = finalScore;

        public short? RetakedScore { get; private set; }

        public short? BrsScore { get; private set; }

        public void SetExpertsScore(short expertsScore)
        {
            ExpertsScore = expertsScore;
        }

        public void SetRetakedScore(short retakedScore)
        {
            RetakedScore = retakedScore;
        }

        public void SetBrsScore(short brsScore)
        {
            BrsScore = brsScore;
        }
    }
}
