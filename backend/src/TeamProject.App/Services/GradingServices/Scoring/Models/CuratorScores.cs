using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.App.Services.GradingServices.Scoring.Models
{
    /// <summary>
    /// Баллы куратору
    /// </summary>
    public class CuratorScores
    {
        /// <summary>
        /// Итоги по итерациям
        /// </summary>
        public IDictionary<IterationId, double> IterationResults { get; } = new Dictionary<IterationId, double>();

        /// <summary>
        /// Суммарная оценка по всем итерациям
        /// </summary>
        public double TotalScore { get; set; }

        /// <summary>
        /// Итоговая оценка
        /// </summary>
        public short FinalScore { get; set; }
    }
}
