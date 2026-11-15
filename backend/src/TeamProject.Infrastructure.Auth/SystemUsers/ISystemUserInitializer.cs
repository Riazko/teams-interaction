namespace TeamProject.Infrastructure.Auth.SystemUsers
{
    internal interface ISystemUserInitializer
    {
        Task InitializeAsync(CancellationToken cancellationToken = default);
    }
}
