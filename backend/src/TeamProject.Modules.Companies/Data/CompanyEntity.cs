using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Modules.Companies.Data
{
    internal class CompanyEntity : IOrleansEntity
    {
        private CompanyEntity()
        {
            // EF
        }

        public CompanyEntity(OrganizationId id, INN inn, OrganizationName displayedName)
        {
            Id = id;
            Inn = inn;
            DisplayedName = displayedName;

            CreatedAt = DateTime.UtcNow;
            Version = EntityVersion.Initial;
        }

        public OrganizationId Id { get; private set; } = null!;

        /// <summary>
        /// ИНН
        /// </summary>
        public INN Inn { get; private set; } = null!;

        /// <summary>
        /// Отображаемое название
        /// </summary>
        public OrganizationName DisplayedName { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime? UpdatedAt { get; set; }

        public EntityVersion Version { get; set; } = null!;

        public void Update(INN inn, OrganizationName displayedName)
        {
            Inn = inn;
            DisplayedName = displayedName;
        }
    }
}
