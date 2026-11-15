using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TeamProject.Infrastructure.FeatureFlags.Implementation;

namespace TeamProject.Infrastructure.FeatureFlags
{
    internal class FeatureFlagsStartupTask(FeatureRegistry featureRegistry, ILogger<FeatureFlagsStartupTask> logger) : IHostedLifecycleService
    {
        public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public async Task StartedAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Инициализация фиче-флагов: запуск");

            try
            {
                await featureRegistry.InitializeAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Инициализация фиче-флагов: ошибка!");
            }

            logger.LogInformation("Инициализация фиче-флагов: выполнена");
        }

        public Task StartingAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StoppedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StoppingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
