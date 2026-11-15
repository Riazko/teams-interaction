namespace TeamProject.App.Services
{
    public class StartupService(ILogger<StartupService> logger) : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Application started");

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Application stopped");

            return Task.CompletedTask;
        }
    }
}
