using Microsoft.Extensions.Logging;
using Quartz;
using TeamProject.Platform.FeatureFlags;

namespace TeamProject.Presentation.Scheduler
{
    public class SchedulerService(
        ISchedulerFactory schedulerFactory,
        IFeatureRegistry featureRegistry,
        ILogger<SchedulerService> logger) : ISchedulerService
    {
        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Запуск Quartz...");

            foreach (var feature in SchedulerFeatures.GetAll())
            {
                await featureRegistry.Add(feature);
            }

            var scheduler = await schedulerFactory.GetScheduler(cancellationToken);

            await scheduler.Start(cancellationToken);

            logger.LogInformation("Планировщик Quartz успешно запущен");
        }

        public async Task StopAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Перевод Quartz в режим ожидания...");

            var scheduler = await schedulerFactory.GetScheduler(cancellationToken);

            if (scheduler.IsStarted)
            {
                // Переводим в standby, чтобы новые задачи не брались в работу, а выполняющиеся завершились корректно через HostedService
                await scheduler.Standby(cancellationToken);
            }

            logger.LogInformation("Планировщик Quartz переведен в режим ожидания");
        }
    }
}
