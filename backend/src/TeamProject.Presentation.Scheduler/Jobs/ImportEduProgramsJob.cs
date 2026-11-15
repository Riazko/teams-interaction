using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    /// <summary>
    /// Импорт образовательных программ
    /// </summary>
    [DisallowConcurrentExecution]
    internal class ImportEduProgramsJob(
        IUpdateProgramsService service,
        IFeatureFlags featureFlags,
        ILogger<ImportEduProgramsJob> logger) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (await featureFlags.IsEnabledAsync(SchedulerFeatures.ImportEduPrograms.Id))
            {
                logger.LogInformation("Запуск выполнения задачи {taskName}...", nameof(ImportEduProgramsJob));

                await service.UpdateProgramsAsync(context.CancellationToken);

                logger.LogInformation("Задача {taskName} выполнена", nameof(ImportEduProgramsJob));
            }
        }
    }
}
