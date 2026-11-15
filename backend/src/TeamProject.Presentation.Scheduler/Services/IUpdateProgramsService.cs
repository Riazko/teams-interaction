namespace TeamProject.Presentation.Scheduler.Services
{
    public interface IUpdateProgramsService
    {
        Task UpdateProgramsAsync(CancellationToken cancellationToken = default);
    }
}
