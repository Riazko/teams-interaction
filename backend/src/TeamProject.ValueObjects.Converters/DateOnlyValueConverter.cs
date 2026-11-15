using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class DateOnlyValueConverter : ValueConverter<DateOnly, DateTime>
    {
        public DateOnlyValueConverter() : base(x => x.ToDateTime(TimeOnly.MinValue), x => DateOnly.FromDateTime(x))
        {
        }
    }
}
