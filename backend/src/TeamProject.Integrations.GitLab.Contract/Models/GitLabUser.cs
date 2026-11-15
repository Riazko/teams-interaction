using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Integrations.GitLab.Contract.Models
{
    public class GitLabUser
    {
        public AccountName Username { get; set; } = null!;

        public EmailAddress Email { get; set; } = null!;

        public string Name { get; set; } = null!;
    }
}
