namespace TeamProject.Presentation.Scheduler.Services
{
    public interface INotifyAboutProjectProtectionService
    {
        Task NotifyAboutProjectProtectionAsync(CancellationToken cancellationToken = default);
    }
}
