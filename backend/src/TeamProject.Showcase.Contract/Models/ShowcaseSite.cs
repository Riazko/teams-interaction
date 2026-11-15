using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Showcase.Contract.Models
{
    public class ShowcaseSite
    {
        public InstanceId Id { get; set; } = null!;

        public bool Completed { get; set; }

        public string Status { get; set; } = null!;

        public EduPeriod EduPeriod { get; set; } = null!;

        public ProjectId ProjectId { get; init; } = null!;

        public string ProjectTitle { get; init; } = null!;

        public CustomerDTO Customer { get; init; } = null!;

        public IEnumerable<EduProgramDTO> Programs { get; init; } = null!;

        public IEnumerable<ExpertDTO> Experts { get; init; } = null!;

        public DocumentId? ImageId { get; init; }

        public ProjectCategories? Categories { get; set; }

        public ExtraProgramDTO? ExtraProgram { get; set; }

        public int? ExpertsScore { get; set; }

        public bool HasExternalCurator { get; set; }

        public ProjectLevel? DifficultyLevel { get; set; }

        public ShowcaseType Showcases { get; set; }

        public IEnumerable<UserGuid> ProgramHeadUserIds { get; set; } = null!;

        public record EduProgramDTO(ProgramId Id, string Title);

        public record CustomerDTO(OrganizationName OrganizationName);

        public record ExpertDTO(OrganizationName OrganizationName);

        public record ExtraProgramDTO(int Id, string Code, string Name);
    }
}
