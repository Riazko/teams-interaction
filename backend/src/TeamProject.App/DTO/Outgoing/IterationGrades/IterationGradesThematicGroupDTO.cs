using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.App.DTO.Outgoing.IterationGrades
{
    public class IterationGradesThematicGroupDTO
    {
        public IterationGradesThematicGroupDTO(ThematicGroupId id, string programTitle, IEnumerable<IterationGradesStudentDTO> students)
        {
            Id = id;
            ProgramTitle = programTitle;
            Students = students;
        }

        public ThematicGroupId Id { get; }

        public string ProgramTitle { get; }

        public IEnumerable<IterationGradesStudentDTO> Students { get; }
    }
}
