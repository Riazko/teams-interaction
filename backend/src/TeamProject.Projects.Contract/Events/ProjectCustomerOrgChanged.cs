using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectCustomerOrgChanged(ProjectId ProjectId, OrganizationName OrganizationName) : IDomainEvent;
}
