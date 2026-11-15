using TeamProject.App.Services.UpdateServices;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class SynchronizeExpertsOnProjectExpertChanged(SynchronizeExpertsService service) : IEventHandler<ProjectExpertChanged>
    {
        public async Task HandleAsync(ProjectExpertChanged message, CancellationToken cancellationToken)
        {
            await service.SynchronizeExpertsAsync(message.ProjectId, cancellationToken);
        }
    }
}
