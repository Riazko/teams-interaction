using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProjectPassportNumberValueConverter : ValueConverter<ProjectPassportNumber, string>
    {
        public ProjectPassportNumberValueConverter() : base(x => x.Value, x => new ProjectPassportNumber(x))
        {
        }
    }
}
