namespace TeamProject.Presentation.Scheduler.Services
{
    public interface IPartnerOutboxService
    {
        Task Execute(CancellationToken cancellationToken = default);
    }
}
