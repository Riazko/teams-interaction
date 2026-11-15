using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProjectIdValueConverter : ValueConverter<ProjectId, int>
    {
        public ProjectIdValueConverter() : base(x => x.Value, x => new ProjectId(x))
        {
        }
    }
}
