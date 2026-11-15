using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Shared.EventBus;
using TeamProject.Showcase.Contract.Events;

namespace TeamProject.Showcase.Consumers
{
    internal class PublishMessageOnSiteVisibilityChanged(IServiceBusClient serviceBusClient) : IEventHandler<ShowcaseSiteVisibilityChanged>
    {
        public async Task HandleAsync(ShowcaseSiteVisibilityChanged message, CancellationToken cancellationToken = default)
        {
            var projectInstanceId = message.ProjectInstanceId;
            var published = message.Published;

            if (message.ShowcaseType == ShowcaseSiteVisibilityChanged.AvailableShowcaseType.Portal)
            {
                await serviceBusClient.SendOnShowcaseSiteVisibilityChangedAsync(projectInstanceId, ShowcaseType.UnivercityShowcase, published, cancellationToken);
            }

            if (message.ShowcaseType == ShowcaseSiteVisibilityChanged.AvailableShowcaseType.EduProgramSites)
            {
                await serviceBusClient.SendOnShowcaseSiteVisibilityChangedAsync(projectInstanceId, ShowcaseType.EducationalProgramShowcase, published, cancellationToken);
            }
        }
    }
}
