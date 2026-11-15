using TeamProject.App.Services.NotifingServices;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.App.Services.BackgroundServices
{
    public class NotifyProjectMembersService(
        IFeatureFlags featureFlags,
        NotifyAboutGradingPeriodBeganService notifyAboutGradingPeriodBeganService,
        NotifyAboutGradingPeriodEndsService notifyAboutGradingPeriodEndsService,
        ILogger<NotifyProjectMembersService> logger) : INotifyProjectMembersService
    {
        public async Task NotifyAsync(CancellationToken cancellationToken = default)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.SendNotifications.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(NotifyProjectMembersService));

                await notifyAboutGradingPeriodBeganService.NotifyAboutGradingPeriodBeganAsync(cancellationToken);

                await notifyAboutGradingPeriodEndsService.NotifyAboutGradingPeriodEndsAsync(cancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(NotifyProjectMembersService));
            }
        }
    }
}
