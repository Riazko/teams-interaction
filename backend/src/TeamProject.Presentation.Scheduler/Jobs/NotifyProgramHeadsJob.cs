using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    /// <summary>
    /// Рассылка уведомлений РОПам (о необходимости модерации сайта-визитки проекта)
    /// </summary>
    [DisallowConcurrentExecution]
    internal class NotifyProgramHeadsJob(
        INotifyProgramHeadsService service,
        IFeatureFlags featureFlags,
        ILogger<NotifyProgramHeadsJob> logger) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.ProgramHeadNotifications.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(NotifyProgramHeadsJob));

                await service.NotifyProgramHeads(context.CancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(NotifyProgramHeadsJob));
            }
        }
    }
}
