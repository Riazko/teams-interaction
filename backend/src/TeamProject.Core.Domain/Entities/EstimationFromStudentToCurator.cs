using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Оценка куратору от студента
    /// </summary>
    public class EstimationFromStudentToCurator
    {
        protected int id;

        private EstimationFromStudentToCurator()
        {
            // EF
        }

        public EstimationFromStudentToCurator(UserGuid creatorId, IterationId iterationId, short score)
        {
            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;

            IterationId = iterationId;

            Score = score;
        }

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public IterationId IterationId { get; private set; } = null!;

        public short Score { get; private set; }

        public string? Comment { get; private set; }

        /// <summary>
        /// Обновить оценку
        /// </summary>
        public EstimationFromStudentToCurator SetScore(short score)
        {
            Score = score;

            return this;
        }

        /// <summary>
        /// Обновить комментарий к оценке
        /// </summary>
        public EstimationFromStudentToCurator SetComment(string? comment)
        {
            Comment = comment;

            return this;
        }
    }
}
