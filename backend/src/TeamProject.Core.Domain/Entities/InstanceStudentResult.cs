using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Оценки студента за проект
    /// </summary>
    public class InstanceStudentResult
    {
        private InstanceStudentResult()
        {
            // EF
        }

        /// <param name="instanceId">Идентификатор экземпляра проекта</param>
        /// <param name="studentId">Идентификатор студента</param>
        /// <param name="finalScore">Итоговый балл</param>
        public InstanceStudentResult(InstanceId instanceId, StudentId studentId, short finalScore, float? coefficient)
        {
            InstanceId = instanceId;
            StudentId = studentId;
            FinalScore = finalScore;
            Coefficient = coefficient;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public StudentId StudentId { get; private set; } = null!;

        /// <summary>
        /// Итоговая оценка (для БРС)
        /// </summary>
        public short? FinalScore { get; private set; }

        public float? Coefficient { get; private set; }

        /// <summary>
        /// Оценка за пересдачу
        /// </summary>
        public short? RetakedScore { get; private set; }

        public string? RetakeComment { get; private set; }

        public DateTime? RetakeDate { get; private set; }

        /// <summary>
        /// Обновить итоговую оценку (для БРС)
        /// </summary>
        public void SetFinalScore(short score, float coefficient)
        {
            FinalScore = score;
            Coefficient = coefficient;
        }

        /// <summary>
        /// Обновить оценку за пересдачу
        /// </summary>
        /// <param name="score">Оценка за пересдачу</param>
        /// <param name="comment">Комментарий к оценке</param>
        public void SetRetakedScore(short score, string? comment)
        {
            RetakedScore = score;
            RetakeComment = comment;
            RetakeDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Удалить результаты пересдачи
        /// </summary>
        public void ClearRetakedScore()
        {
            RetakedScore = null;
            RetakeComment = null;
            RetakeDate = null;
        }
    }
}
