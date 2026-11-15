using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    [DisallowConcurrentExecution]
    internal class SendProjectProtectionInvitesJob(
        INotifyAboutProjectProtectionService service,
        IFeatureFlags featureFlags,
        ILogger<SendProjectProtectionInvitesJob> logger) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.ProtectionInvitations.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(SendProjectProtectionInvitesJob));

                await service.NotifyAboutProjectProtectionAsync(context.CancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(SendProjectProtectionInvitesJob));
            }

        }
    }
}
