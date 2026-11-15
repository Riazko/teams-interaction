using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.GitLab.Contract.Models;

namespace TeamProject.Integrations.GitLab.Contract
{
    public interface IGitLabService
    {
        public Task<GitLabGroupId> CreateGroupAsync(GitLabGroup groupData, CancellationToken cancellationToken = default);

        public Task UpdateGroupAsync(GitLabGroupId groupId, GitLabGroup groupData, CancellationToken cancellationToken = default);

        public Task<GitLabUserId?> GetUserAsync(AccountName username, CancellationToken cancellationToken = default);

        public Task<GitLabUserId> CreateUserAsync(GitLabUser userData, CancellationToken cancellationToken = default);

        public Task UpdateUserAsync(GitLabUserId userId, GitLabUser userData, CancellationToken cancellationToken = default);

        public Task<IEnumerable<GitLabGroupMember>> GetGroupMembersAsync(GitLabGroupId groupId, CancellationToken cancellationToken = default);

        public Task CreateGroupMemberAsync(GitLabGroupId groupId, GitLabUserId userId, GitLabAccessLevel accessLevel, CancellationToken cancellationToken = default);

        public Task UpdateGroupMemberAsync(GitLabGroupId groupId, GitLabUserId userId, GitLabAccessLevel accessLevel, CancellationToken cancellationToken = default);

        public Task DeleteGroupMemberAsync(GitLabGroupId groupId, GitLabUserId userId, CancellationToken cancellationToken = default);
    }
}
