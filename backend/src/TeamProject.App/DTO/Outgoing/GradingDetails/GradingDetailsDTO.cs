using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.DTO.Outgoing.GradingDetails
{
    public class GradingDetailsDTO
    {
        private readonly List<GradingDetailsIterationDTO> iterations = new();
        private readonly List<GradingDetailsStudentDTO> students = new();

        public bool ShowStudentToCuratorScores { get; set; }

        public IEnumerable<GradingDetailsStudentDTO> Students
        {
            get => students;
        }

        public IEnumerable<GradingDetailsIterationDTO> Iterations
        {
            get => iterations;
        }

        public void AddIteration(IterationId id, string title, bool isEditable, GradingDetailsIterationScoresDTO scores)
        {
            iterations.Add(new GradingDetailsIterationDTO(id, title, isEditable, scores));
        }

        public void AddStudent(StudentId id, string fullname)
        {
            students.Add(new GradingDetailsStudentDTO(id, fullname));
        }
    }
}
