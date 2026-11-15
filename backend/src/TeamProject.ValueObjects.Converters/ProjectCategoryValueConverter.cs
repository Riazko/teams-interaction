using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProjectCategoryValueConverter : ValueConverter<ProjectCategory, string>
    {
        public ProjectCategoryValueConverter() : base(x => x.ToString(), x => ProjectCategory.Parse(x))
        {
        }
    }
}
