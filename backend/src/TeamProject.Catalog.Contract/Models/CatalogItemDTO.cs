using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Catalog.Contract.Models
{
    public record CatalogItemDTO
    {
        public required InstanceId Id { get; init; }

        public required ProjectId ProjectId { get; init; }

        public required InstanceNumber InstanceNumber { get; init; }

        public required EduYear EduYear { get; init; }

        public required EduTerm EduTerm { get; init; }

        public required bool IsActive { get; init; }

        public required ProjectPassportNumber PassportNumber { get; init; }

        public required ProjectKind ProjectKind { get; init; }

        public required string Title { get; init; }

        public required IEnumerable<string> ShortTitles { get; init; }

        public required IEnumerable<string> TitlesForDiploma { get; init; }

        public string? Description { get; init; }

        public OrganizationId? CustomerOrganizationId { get; init; }

        public required OrganizationName CustomerOrganizationName { get; init; }

        public required int NumberOfIterations { get; init; }

        public required int NumberOfStudents { get; init; }

        public PrimaryProgramHead? MainProgramHead { get; init; }

        public PrimaryCurator? MainCurator { get; init; }

        public required IEnumerable<Curator> AdditionalCurators { get; init; }

        public required IEnumerable<Student> Students { get; init; }

        public required IEnumerable<ProgramId> ProgramIds { get; init; }

        public required IEnumerable<UserGuid> UserIds { get; init; }

        /// <summary>
        /// Сведения о главном кураторе
        /// </summary>
        public record PrimaryCurator(UserGuid? UserId, string PersonName, string? AvatarUrl, bool IsExternal);

        /// <summary>
        /// Сведения о кураторе
        /// </summary>
        public record Curator(UserGuid? UserId, string PersonName, string? AvatarUrl);

        /// <summary>
        /// Сведения о студенте
        /// </summary>
        public record Student(UserGuid? UserId, string PersonName, string? AvatarUrl, string? Role);

        /// <summary>
        /// Сведения о главном РОПе
        /// </summary>
        public record PrimaryProgramHead(UserGuid Id); //, string PersonName);
    }
}
