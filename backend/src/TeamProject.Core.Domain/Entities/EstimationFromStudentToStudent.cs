using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Entities
{
    public class EstimationFromStudentToStudent
    {
        protected int id;

        private EstimationFromStudentToStudent()
        {
            // EF
        }

        public EstimationFromStudentToStudent(UserGuid creatorId, IterationId iterationId, StudentId studentId, short score)
        {
            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;

            IterationId = iterationId;
            StudentId = studentId;

            Score = score;
        }

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public IterationId IterationId { get; private set; } = null!;

        public StudentId StudentId { get; private set; } = null!;

        public short Score { get; private set; }

        public string? Comment { get; private set; }

        /// <summary>
        /// Обновить оценку
        /// </summary>
        public EstimationFromStudentToStudent SetScore(short score)
        {
            Score = score;

            return this;
        }

        /// <summary>
        /// Обновить комментарий к оценке
        /// </summary>
        public EstimationFromStudentToStudent SetComment(string? comment)
        {
            Comment = comment;

            return this;
        }
    }
}
