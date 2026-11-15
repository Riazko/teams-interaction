using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Services.GradingServices.Scoring.Helpers
{
    /// <summary>
    /// Вспомогательный класс для вычисления суммарной оценки студентов по всем итерациям
    /// </summary>
    public static class TotalScoresCalculator
    {
        public static IDictionary<StudentId, double> CalculateTotalScores(
            IEnumerable<IterationId> iterationIds,
            IEnumerable<StudentId> studentIds,
            IDictionary<IterationId, IDictionary<StudentId, StudentIterationResult>> iterationResults)
        {
            var totalScores = new Dictionary<StudentId, double>();

            foreach (var studentId in studentIds)
            {
                double totalScore = 0;

                foreach (var iterationId in iterationIds)
                {
                    totalScore += iterationResults[iterationId][studentId].Score;
                }

                totalScores.TryAdd(studentId, totalScore);
            }

            return totalScores;
        }
    }
}
