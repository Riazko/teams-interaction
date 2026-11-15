using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Modules.Companies.Contract.Events;
using TeamProject.Projects.Domain.Interfaces;
using TeamProject.Shared.EventBus;

namespace TeamProject.Projects.Consumers
{
    internal class UpdateProjectsOnCompanyTitleChanged(IProjectRepository projectRepository) : IEventHandler<CompanyTitleChanged>
    {
        public async Task HandleAsync(CompanyTitleChanged eventData, CancellationToken cancellationToken)
        {
            await UpdateCustomerOrgTitleAsync(eventData.Id, eventData.Title, cancellationToken);
            await UpdateExpertOrgTitleAsync(eventData.Id, eventData.Title, cancellationToken);

            await projectRepository.SaveChangesAsync(cancellationToken);
        }

        private async Task UpdateCustomerOrgTitleAsync(OrganizationId organizationId, OrganizationName organizationTitle, CancellationToken cancellationToken)
        {
            var projectIds = await projectRepository.GetProjectIdsByCustomerOrgIdAsync(organizationId, cancellationToken);

            foreach (var projectId in projectIds)
            {
                var project = await projectRepository.GetByIdAsync(projectId, cancellationToken);

                if (project is null) continue;

                project.SetCustomerOrganizationTitle(organizationTitle);
            }
        }

        private async Task UpdateExpertOrgTitleAsync(OrganizationId organizationId, OrganizationName organizationTitle, CancellationToken cancellationToken)
        {
            var projectIds = await projectRepository.GetProjectIdsByExpertOrgIdAsync(organizationId, cancellationToken);

            foreach (var projectId in projectIds)
            {
                var project = await projectRepository.GetByIdAsync(projectId, cancellationToken);

                if (project is null) continue;

                project.UpdateExpertOrganizationTitle(organizationId, organizationTitle);
            }
        }
    }
}
