using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.App.Services.GradingServices.Scoring.Models
{
    public class StudentScores
    {
        /// <summary>
        /// Итоги по итерациям
        /// </summary>
        public IDictionary<IterationId, StudentIterationResult> IterationResults { get; } = new Dictionary<IterationId, StudentIterationResult>();

        /// <summary>
        /// Суммарная оценка по всем итерациям
        /// </summary>
        public float TotalScore { get; set; }

        /// <summary>
        /// Коэффициент участия
        /// </summary>
        public float Coefficient { get; set; }

        /// <summary>
        /// Итоговая оценка
        /// </summary>
        public short FinalScore { get; set; }
    }
}
