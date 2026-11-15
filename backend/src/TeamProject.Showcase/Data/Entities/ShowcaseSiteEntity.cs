using NpgsqlTypes;
using System.Collections.ObjectModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;
using TeamProject.Showcase.Contract.Events;

namespace TeamProject.Showcase.Data.Entities
{
    internal class ShowcaseSiteEntity : Entity
    {
        private ShowcaseSiteEntity() { }

        public ShowcaseSiteEntity(InstanceId id, ProjectId projectId, EduPeriod eduPeriod)
        {
            Id = id;
            ProjectId = projectId;
            EduYear = eduPeriod.Year;
            EduTerm = eduPeriod.Term;
        }

        public InstanceId Id { get; set; } = null!;

        public bool Completed { get; set; }

        public string Status { get; private set; } = null!;

        public void SetStatus(string status)
        {
            if (Status == status) return;

            var isPublishedBefore = IsPublished();

            Status = status;

            var isPublished = IsPublished();

            if (isPublished != isPublishedBefore)
            {
                if (Showcases.HasFlag(ShowcaseType.UnivercityShowcase))
                {
                    AddDomainEvent(new ShowcaseSiteVisibilityChanged(Id, ShowcaseSiteVisibilityChanged.AvailableShowcaseType.Portal, isPublished));
                }

                if (Showcases.HasFlag(ShowcaseType.EducationalProgramShowcase))
                {
                    AddDomainEvent(new ShowcaseSiteVisibilityChanged(Id, ShowcaseSiteVisibilityChanged.AvailableShowcaseType.EduProgramSites, isPublished));
                }
            }
        }

        public EduYear EduYear { get; private set; } = null!;

        public EduTerm EduTerm { get; private set; } = null!;

        public void SetEduPeriod(EduPeriod eduPeriod)
        {
            EduYear = eduPeriod.Year;
            EduTerm = eduPeriod.Term;
        }

        public EduPeriod EduPeriod => new(EduYear, EduTerm);

        public ProjectId ProjectId { get; private set; } = null!;

        public void SetProjectId(ProjectId projectId) => ProjectId = projectId;

        public string ProjectTitle { get; private set; } = null!;

        public void SetProjectTitle(string projectTitle) => ProjectTitle = projectTitle;

        public bool IsDigital { get; private set; }
        public bool IsSocial { get; private set; }
        public bool IsUmnots { get; private set; }
        public bool IsDevelopment { get; private set; }

        /// <summary>
        /// Категории проекта
        /// </summary>
        public ProjectCategories Categories
        {
            get
            {
                ProjectCategories categories = ProjectCategories.None;

                if (IsDigital) categories |= ProjectCategories.Digital;
                if (IsSocial) categories |= ProjectCategories.Social;
                if (IsUmnots) categories |= ProjectCategories.Umnots;
                if (IsDevelopment) categories |= ProjectCategories.Development;

                return categories;
            }
        }

        public void SetCategories(ProjectCategories? categories)
        {
            if (categories.HasValue)
            {
                IsDigital = categories.Value.HasFlag(ProjectCategories.Digital);
                IsSocial = categories.Value.HasFlag(ProjectCategories.Social);
                IsDevelopment = categories.Value.HasFlag(ProjectCategories.Development);
                IsUmnots = categories.Value.HasFlag(ProjectCategories.Umnots);
            }
            else
            {
                IsDigital = false;
                IsSocial = false;
                IsDevelopment = false;
                IsUmnots = false;
            }
        }

        private string programsJson = "[]";

        public IEnumerable<EduProgramEntity> EduPrograms
        {
            get => JsonSerializer.Deserialize<IEnumerable<EduProgram>>(programsJson, jsonSerializerOptions)?.Select(x => new EduProgramEntity(new ProgramId(x.Id), x.Title)) ?? [];
        }

        public void SetEduPrograms(IEnumerable<EduProgramEntity> eduPrograms)
        {
            programsJson = JsonSerializer.Serialize(eduPrograms.Select(x => new EduProgram(x.Id.Value, x.Title)), jsonSerializerOptions);
        }

        public OrganizationName CustomerOrganizationName { get; private set; } = null!;

        public void SetCustomerOrganizationName(OrganizationName organization) => CustomerOrganizationName = organization;

        private string expertsJson = "[]";

        public IEnumerable<OrganizationName> ExpertOrganizations
        {
            get => JsonSerializer.Deserialize<IEnumerable<Expert>>(expertsJson, jsonSerializerOptions)?.Select(x => x.OrganizationName).Distinct().Select(x => new OrganizationName(x)) ?? [];
        }

        public void SetExpertOrganizations(IEnumerable<OrganizationName> organizations)
        {
            expertsJson = JsonSerializer.Serialize(organizations.Select(x => new Expert(x.Value)), jsonSerializerOptions);
        }

        public DocumentId? ImageId { get; set; }

        private Guid[] programManagerIds;

        public IEnumerable<UserGuid> ProgramManagerIds => programManagerIds.Select(x => new UserGuid(x));

        public void SetProgramHeadUserIds(IEnumerable<UserGuid> userIds)
        {
            programManagerIds = [.. userIds.Select(x => x.Value)];
        }

        private string? extraProgram = null;

        public ExtraProgramEntity? ExtraProgram
        {
            get => !string.IsNullOrEmpty(extraProgram) ? JsonSerializer.Deserialize<ExtraProgramEntity>(extraProgram, jsonSerializerOptions) : null;
        }

        public void SetExtraProgram(int id, string code, string name)
        {
            extraProgram = JsonSerializer.Serialize(new ExtraProgramEntity(id, code, name), jsonSerializerOptions);
        }

        public void RemoveExtraProgram()
        {
            extraProgram = null;
        }

        public ShowcaseType Showcases { get; private set; }

        public void SetShowcases(ShowcaseType showcaseType)
        {
            var isPortalShowcaseVisibilityChanged = Showcases.HasFlag(ShowcaseType.UnivercityShowcase) != showcaseType.HasFlag(ShowcaseType.UnivercityShowcase);
            var isEduProgramSitesShowcaseVisibilityChanged = Showcases.HasFlag(ShowcaseType.EducationalProgramShowcase) != showcaseType.HasFlag(ShowcaseType.EducationalProgramShowcase);

            Showcases = showcaseType;

            if (IsPublished())
            {
                // события генерируем только если визитка в принципе одобрена к публикации
                // в противном случае все равно ее не видно ни на одной из витрин проектов

                if (isPortalShowcaseVisibilityChanged)
                {
                    AddDomainEvent(new ShowcaseSiteVisibilityChanged(Id, ShowcaseSiteVisibilityChanged.AvailableShowcaseType.Portal, Showcases.HasFlag(ShowcaseType.UnivercityShowcase)));
                }

                if (isEduProgramSitesShowcaseVisibilityChanged)
                {
                    AddDomainEvent(new ShowcaseSiteVisibilityChanged(Id, ShowcaseSiteVisibilityChanged.AvailableShowcaseType.EduProgramSites, Showcases.HasFlag(ShowcaseType.EducationalProgramShowcase)));
                }
            }
        }

        /// <summary>
        /// СОЭК
        /// </summary>
        public int? ExpertsScore { get; private set; }

        public void SetExpertsScore(int? expertsScore) => ExpertsScore = expertsScore;

        public bool HasExternalCurator { get; set; }

        public ProjectLevel? DifficultyLevel { get; private set; }

        public void SetDifficultyLevel(ProjectLevel? level) => DifficultyLevel = level;

        public DateTime UpdatedAt { get; set; }

        public NpgsqlTsVector FullTextSearchData { get; set; } = null!;

        public bool IsPublished() => Status is not null && Status.Equals("published", StringComparison.OrdinalIgnoreCase);

        private record Expert(string OrganizationName);
        private record EduProgram(int Id, string Title);

        private readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            WriteIndented = false,
        };

        public record EduProgramEntity(ProgramId Id, string Title);
        public record ExtraProgramEntity(int Id, string Code, string Name);
    }
}
