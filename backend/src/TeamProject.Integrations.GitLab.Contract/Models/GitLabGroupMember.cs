using TeamProject.Domain.ValueObjects.GitLab;

namespace TeamProject.Integrations.GitLab.Contract.Models
{
    public record GitLabGroupMember(GitLabUserId GitLabUserId, GitLabAccessLevel GitLabAccessLevel);
}
