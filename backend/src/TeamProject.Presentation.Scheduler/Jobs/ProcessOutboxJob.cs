using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    /// <summary>
    /// Реализация Transactional Outbox (отправка данных во внешние системы)
    /// </summary>
    [DisallowConcurrentExecution]
    internal class ProcessOutboxJob(
        IPartnerOutboxService partnerOutbox,
        IFeatureFlags featureFlags) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.Outbox.Id))
            {
                await partnerOutbox.Execute(context.CancellationToken);
            }
        }
    }
}
