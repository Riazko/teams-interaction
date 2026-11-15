namespace TeamProject.Presentation.Scheduler.Services
{
    public interface INotifyProgramHeadsService
    {
        Task NotifyProgramHeads(CancellationToken cancellationToken = default);
    }
}
