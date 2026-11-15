using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Shared;

namespace TeamProject.Modules.Companies.Contract.Events
{
    public record CompanyTitleChanged(OrganizationId Id, OrganizationName Title) : IDomainEvent;
}
