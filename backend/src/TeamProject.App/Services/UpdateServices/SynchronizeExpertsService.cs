using Microsoft.EntityFrameworkCore;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Projects.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Services.UpdateServices
{
    public class SynchronizeExpertsService(
        IUsersModule usersModule,
        IProjectsModuleAPI projectsModule,
        ICoreDbContext dbContext,
        IEventBus eventBus,
        ILogger<SynchronizeExpertsService> logger)
    {
        private record ExpertUserAndOrgName(Guid UserGuid, OrganizationId OrganizationId, string OrgName);

        public async Task SynchronizeExpertsAsync(ProjectId projectId, CancellationToken cancellationToken = default)
        {
            var experts = await LoadProjectExperts(projectId, cancellationToken);

            await SaveProjectExperts(projectId, experts, cancellationToken);
        }

        private async Task<List<ExpertUserAndOrgName>> LoadProjectExperts(ProjectId projectId, CancellationToken cancellationToken)
        {
            var expertUserIds = new List<ExpertUserAndOrgName>();

            var project = await projectsModule.GetProjectAsync(projectId, cancellationToken);
            var experts = project.ProjectExperts;

            foreach (var expert in experts)
            {
                var expertPersonId = await usersModule.GetOrCreateAsync(expert.PersonId, cancellationToken);

                expertUserIds.Add(new ExpertUserAndOrgName(expertPersonId.Value, expert.OrganizationId, expert.OrganizationName.Value));
            }

            return expertUserIds;
        }

        private async Task SaveProjectExperts(ProjectId projectId, IEnumerable<ExpertUserAndOrgName> experts, CancellationToken cancellationToken)
        {
            var instances = await dbContext.GetProjectInstancesByProjectIdAsync(projectId, cancellationToken);

            var invitedUserGuids = instances.SelectMany(instance => instance.InvitedExperts.Select(invite => invite.UserId));
            var commonUserGuids = experts.Select(x => x.UserGuid).Except(invitedUserGuids).ToHashSet();

            foreach (var projectInstance in instances)
            {
                var instanceExistingExperts = projectInstance.Experts.Select(x => x.PersonId).ToHashSet();
                var instanceInvitedExperts = projectInstance.InvitedExperts.Select(x => x.UserId).ToHashSet();

                var instanceExperts = new HashSet<Guid>(commonUserGuids);
                instanceExperts.UnionWith(instanceInvitedExperts);

                var expertsForCreating = instanceExperts.Except(instanceExistingExperts);
                var expertsForUpdating = instanceExistingExperts.Intersect(instanceExperts);
                var expertsForDeleting = instanceExistingExperts.Except(instanceExperts);

                foreach (var personId in expertsForCreating)
                {
                    var expert = experts.SingleOrDefault(x => x.UserGuid == personId);

                    if (expert is not null)
                    {
                        var expertUserGuid = new UserGuid(personId);

                        projectInstance.AddExpert(expertUserGuid, expert.OrganizationId, expert.OrgName);

                        logger.LogInformation("Project instance [{instanceId}]: expert user [{userId}] added", projectInstance.Id, expert.UserGuid);
                    }
                }

                foreach (var personId in expertsForUpdating)
                {
                    var expert = experts.SingleOrDefault(x => x.UserGuid == personId);

                    if (expert is not null)
                    {
                        projectInstance.Experts.SingleOrDefault(x => x.PersonId == personId)?.SetOrganization(expert.OrganizationId, expert.OrgName);
                    }
                }

                foreach (var personId in expertsForDeleting)
                {
                    projectInstance.RemoveExpert(personId);

                    logger.LogInformation("Project instance [{instanceId}]: expert user [{userId}] deleted", projectInstance.Id, personId);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            // TODO: передавать ид персон
            await Task.WhenAll(instances.Select(instance => eventBus.PublishAsync(new ProjectInstanceExpertsChanged(instance.Id), cancellationToken)));
        }
    }
}
