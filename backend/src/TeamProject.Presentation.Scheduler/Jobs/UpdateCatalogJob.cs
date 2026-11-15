using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    [DisallowConcurrentExecution]
    internal class UpdateCatalogJob(
        IUpdateCatalogService service,
        IFeatureFlags featureFlags,
        ILogger<UpdateCatalogJob> logger) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.CatalogUpdating.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(UpdateCatalogJob));

                await service.Execute(context.CancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(UpdateCatalogJob));
            }
        }
    }
}
