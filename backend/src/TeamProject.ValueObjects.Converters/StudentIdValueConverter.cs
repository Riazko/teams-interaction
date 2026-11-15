using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class StudentIdValueConverter : ValueConverter<StudentId, string>
    {
        public StudentIdValueConverter() : base(x => x.Value, x => new StudentId(x))
        {
        }
    }
}
