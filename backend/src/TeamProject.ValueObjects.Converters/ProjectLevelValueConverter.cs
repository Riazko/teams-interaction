using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProjectLevelValueConverter : ValueConverter<ProjectLevel, string>
    {
        public ProjectLevelValueConverter() : base(x => x.ToString(), x => ProjectLevel.Parse(x))
        {
        }
    }
}
