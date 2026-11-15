using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    /// <summary>
    /// Автоматическое одобрение публикации сайтов-визиток при отсутствии ответа от заказчика
    /// </summary>
    [DisallowConcurrentExecution]
    internal class AutoApproveShowcaseJob(
        IAutoApproveShowcaseService service,
        IFeatureFlags featureFlags,
        ILogger<AutoApproveShowcaseJob> logger) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.RunDailyTasks.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(AutoApproveShowcaseJob));

                await service.AutoApproveShowcases(context.CancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(AutoApproveShowcaseJob));
            }
        }
    }
}
