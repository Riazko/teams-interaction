namespace TeamProject.Modules.Teams.Contract
{
    public interface ITeamsModule
    {
        Task<bool> UpdateSubgroupAsync(string payload, CancellationToken cancellationToken = default);

        Task<bool> DeleteSubgroupAsync(string payload, CancellationToken cancellationToken = default);
    }
}
