using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class GroupIdValueConverter : ValueConverter<StudentGroupId, string>
    {
        public GroupIdValueConverter() : base(x => x.Value, x => new StudentGroupId(x))
        {
        }
    }
}
