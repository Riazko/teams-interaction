using TeamProject.App.Services.GradingServices.Scoring.Models;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Services.GradingServices.Scoring.Helpers
{
    /// <summary>
    /// Расчет итоговых оценок студентов
    /// </summary>
    public static class FinalScoresCalculator
    {
        /// <summary>
        /// Вычислить итоговые оценки для заданного набора студентов
        /// </summary>
        /// <param name="studentIds">Студенты, к максимальному баллу среди которых будет нормирована оценка</param>
        /// <param name="expertsScore">СОЭК</param>
        public static IDictionary<StudentId, StudentScores> Calculate(IEnumerable<StudentId> studentIds, IDictionary<StudentId, double> totalScores, short expertsScore)
        {
            var studentsTotalScores = new List<double>();

            foreach (var studentId in studentIds)
            {
                if (totalScores.TryGetValue(studentId, out var totalScore))
                {
                    studentsTotalScores.Add(totalScore);
                }
            }

            double maxScore = studentsTotalScores.Any() ? studentsTotalScores.Max() : 0;

            var studentsResult = new Dictionary<StudentId, StudentScores>();

            foreach (var studentId in studentIds)
            {
                totalScores.TryGetValue(studentId, out double totalScore);

                var coefficient = 0 < maxScore ? totalScore / maxScore : 0;

                /*
                 * Без предварительного округления до 2х знаков после запятой возникает расхождение со старыми сохраненными оценками
                 */
                var finalScore = Math.Round(coefficient * expertsScore, 2, MidpointRounding.AwayFromZero);

                var studentScores = new StudentScores()
                {
                    TotalScore = (float)Math.Round(totalScore, 2, MidpointRounding.AwayFromZero),
                    Coefficient = (float)Math.Round(coefficient, 2, MidpointRounding.AwayFromZero),
                    FinalScore = (short)Math.Round(finalScore, 0, MidpointRounding.AwayFromZero),
                };

                studentsResult.Add(studentId, studentScores);
            }

            return studentsResult;
        }
    }
}
