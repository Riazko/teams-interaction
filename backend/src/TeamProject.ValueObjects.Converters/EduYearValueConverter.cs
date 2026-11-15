using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class EduYearValueConverter : ValueConverter<EduYear, int>
    {
        public EduYearValueConverter() : base(x => x.GetValue(), x => new EduYear(x))
        {
        }
    }
}
