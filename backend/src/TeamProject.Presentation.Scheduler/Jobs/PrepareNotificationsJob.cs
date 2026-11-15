using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    [DisallowConcurrentExecution]
    internal class PrepareNotificationsJob(
        INotifyProjectMembersService service,
        IFeatureFlags featureFlags,
        ILogger<PrepareNotificationsJob> logger) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.SendNotifications.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(PrepareNotificationsJob));

                await service.NotifyAsync(context.CancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(PrepareNotificationsJob));
            }
        }
    }
}
