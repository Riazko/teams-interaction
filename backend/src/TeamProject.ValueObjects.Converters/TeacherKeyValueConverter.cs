using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class TeacherKeyValueConverter : ValueConverter<TeacherKey, string>
    {
        public TeacherKeyValueConverter() : base(x => x.Value, x => new TeacherKey(x))
        {
        }
    }
}
