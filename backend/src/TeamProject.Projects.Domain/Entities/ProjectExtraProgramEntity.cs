using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Projects.Domain.Entities
{
    public class ProjectExtraProgramEntity
    {
        private ProjectExtraProgramEntity() { }

        public ProjectExtraProgramEntity(ProjectId projectId, int programId, string code, string name)
        {
            ProjectId = projectId;
            ProgramId = programId;
            Code = code;
            Name = name;
        }

        public ProjectId ProjectId { get; private set; } = null!;

        public int ProgramId { get; private set; }

        public string Code { get; private set; } = null!;

        public string Name { get; private set; } = null!;

        public void ChangeExtraProgram(int programId, string code, string name)
        {
            ProgramId = programId;
            Code = code;
            Name = name;
        }
    }
}
