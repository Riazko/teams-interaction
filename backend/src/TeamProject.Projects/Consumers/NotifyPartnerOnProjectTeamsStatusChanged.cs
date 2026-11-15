using Microsoft.Extensions.Logging;
using TeamProject.Domain.Events;
using TeamProject.Projects.Domain.Interfaces;
using TeamProject.Shared.EventBus;

namespace TeamProject.Projects.Consumers
{
    internal class NotifyPartnerOnProjectTeamsStatusChanged(IProjectProvider provider, ILogger<NotifyPartnerOnProjectTeamsStatusChanged> logger) : IEventHandler<ProjectTeamsStatusChanged>
    {
        public async Task HandleAsync(ProjectTeamsStatusChanged message, CancellationToken cancellationToken)
        {
            logger.LogInformation("The project {projectId} team status changed. Has students: {hasStudents}", message.ProjectId, message.HasStudents);

            await provider.NotifyAboutTeamsStatusChangedAsync(message.ProjectId, message.HasStudents, cancellationToken);
        }
    }
}
