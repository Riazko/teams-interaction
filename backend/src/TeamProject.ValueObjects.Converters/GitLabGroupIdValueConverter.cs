using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.GitLab;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class GitLabGroupIdValueConverter : ValueConverter<GitLabGroupId, int>
    {
        public GitLabGroupIdValueConverter() : base(x => x.Value, x => new GitLabGroupId(x))
        {
        }
    }
}
