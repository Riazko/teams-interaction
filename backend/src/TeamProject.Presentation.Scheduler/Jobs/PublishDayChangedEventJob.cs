using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Domain.Events;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Shared.EventBus;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    /// <summary>
    /// Публикация события "Наступление нового дня"
    /// </summary>
    [DisallowConcurrentExecution]
    internal class PublishDayChangedEventJob(
        ILogger<PublishDayChangedEventJob> logger,
        IEventBus eventBus,
        IFeatureFlags featureFlags) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.RunDailyTasks.Id))
            {
                logger.LogInformation("Наступил новый день: запускаем ежедневные задачи");

                await eventBus.PublishAsync(new DailyTimerTriggeredEvent(), context.CancellationToken);
            }
        }
    }
}
