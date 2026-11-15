using TeamProject.Domain.ValueObjects.Organization;

namespace TeamProject.Modules.Companies.Grains.Company
{
    [GenerateSerializer]
    internal class CompanyState
    {
        [Id(0)]
        public INN Inn { get; set; } = null!;

        [Id(1)]
        public OrganizationName DisplayedName { get; set; } = null!;
    }
}
