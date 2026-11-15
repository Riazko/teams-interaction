using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.DTO.Outgoing.IterationGrades
{
    /// <summary>
    /// Информация о студенте и его оценке
    /// </summary>
    public class IterationGradesStudentDTO
    {
        public IterationGradesStudentDTO(StudentId studentId, PersonDTO person, string? role, short? score, string? comment)
        {
            StudentId = studentId;
            Person = person;
            Role = role;
            Score = score;
            Comment = comment;
        }

        /// <summary>
        /// Идентификатор студента
        /// </summary>
        public StudentId StudentId { get; }

        /// <summary>
        /// Сведения о персоне
        /// </summary>
        public PersonDTO Person { get; }

        /// <summary>
        /// Роль в проекте
        /// </summary>
        public string? Role { get; }

        /// <summary>
        /// Оценка
        /// </summary>
        public short? Score { get; }

        /// <summary>
        /// Комментарий к оценке
        /// </summary>
        public string? Comment { get; }
    }
}
