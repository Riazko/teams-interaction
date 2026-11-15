using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Showcase.Queries
{
    internal class GetShowcaseQuery(Pagination pagination)
    {
        public ShowcaseType? ShowcaseType { get; set; }

        public string? Status { get; set; }

        public Pagination Pagination => pagination;

        public EduYear? EduYear { get; set; }
        public EduTerm? EduTerm { get; set; }

        public UserGuid? ProgramHeadUserId { get; set; }

        public IEnumerable<ProgramId>? ProgramIds { get; set; }

        public IEnumerable<int>? ExtraProgramIds { get; set; }

        public string? SearchText { get; set; }

        public ProjectCategories Categories { get; set; } = ProjectCategories.None;

        public bool OnlyWithExperts { get; set; }

        public bool OnlyWithExternalCurator { get; set; }

        public IEnumerable<ProjectLevel>? DifficultyLevels { get; set; }

        public IEnumerable<ScoresPeriod>? ExpertsScores { get; set; }

        public IEnumerable<OrganizationName>? CustomerOrgNames { get; set; }

        public record ScoresPeriod(int MinValue, int MaxValue);
    }
}
