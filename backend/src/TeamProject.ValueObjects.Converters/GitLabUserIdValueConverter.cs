using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.GitLab;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class GitLabUserIdValueConverter : ValueConverter<GitLabUserId, int>
    {
        public GitLabUserIdValueConverter() : base(x => x.Value, x => new GitLabUserId(x))
        {
        }
    }
}
