using TeamProject.App.Services.ShowcaseServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnShowcaseSiteUpdateRequested
{
    internal class UpdateSiteOnShowcaseSiteUpdateRequested(UpdateShowcaseService service) : IEventHandler<ShowcaseSiteUpdateRequested>
    {
        public async Task HandleAsync(ShowcaseSiteUpdateRequested message, CancellationToken cancellationToken)
        {
            await service.MakeSnapshotAsync(message.ProjectInstanceId, cancellationToken);
        }
    }
}
