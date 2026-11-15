namespace TeamProject.Presentation.Scheduler.Services
{
    public interface INotifyProjectMembersService
    {
        Task NotifyAsync(CancellationToken cancellationToken = default);
    }
}
