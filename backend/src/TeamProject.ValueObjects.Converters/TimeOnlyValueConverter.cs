using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class TimeOnlyValueConverter : ValueConverter<TimeOnly, TimeSpan>
    {
        public TimeOnlyValueConverter() : base(x => x.ToTimeSpan(), x => TimeOnly.FromTimeSpan(x))
        {
        }
    }
}
