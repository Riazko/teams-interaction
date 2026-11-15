namespace TeamProject.Presentation.Scheduler.Services
{
    public interface IUpdateCatalogService
    {
        Task Execute(CancellationToken cancellationToken = default);
    }
}
