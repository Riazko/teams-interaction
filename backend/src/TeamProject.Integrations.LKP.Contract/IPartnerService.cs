namespace TeamProject.Integrations.LKP.Contract
{
    public interface IPartnerService
    {
        public Task InviteExpertsAsync(int projectId, IEnumerable<Guid> inviteIds, CancellationToken cancellationToken = default);
    }
}
