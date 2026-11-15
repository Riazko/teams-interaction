namespace TeamProject.Presentation.Scheduler
{
    public interface ISchedulerService
    {
        Task StartAsync(CancellationToken cancellationToken = default);

        Task StopAsync(CancellationToken cancellationToken = default);
    }
}
