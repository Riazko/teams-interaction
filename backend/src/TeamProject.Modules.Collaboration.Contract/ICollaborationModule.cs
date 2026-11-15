namespace TeamProject.Modules.Collaboration.Contract
{
    public interface ICollaborationModule
    {
        Task<bool> SavePublicationResponseAsync(string payload, CancellationToken cancellationToken = default);

        Task<bool> SaveProjectInstanceReviewAsync(string payload, CancellationToken cancellationToken = default);
    }
}
