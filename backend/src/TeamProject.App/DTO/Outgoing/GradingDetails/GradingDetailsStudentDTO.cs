using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.DTO.Outgoing.GradingDetails
{
    public class GradingDetailsStudentDTO
    {
        public GradingDetailsStudentDTO(StudentId id, string fullname)
        {
            Id = id;
            Fullname = fullname;
        }

        public StudentId Id { get; }

        public string Fullname { get; }
    }
}
