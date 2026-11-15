using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.App.DTO.Outgoing.GradingResult
{
    public class GradingResultThematicGroup
    {
        public GradingResultThematicGroup(ThematicGroupId id, string title, GradingResultCuratorDTO? curator, IEnumerable<GradingResultStudentDTO> students)
        {
            Id = id;
            Title = title;
            Curator = curator;
            Students = students;
        }

        public ThematicGroupId Id { get; }

        public string Title { get; }

        public GradingResultCuratorDTO? Curator { get; }

        public IEnumerable<GradingResultStudentDTO> Students { get; }
    }
}
