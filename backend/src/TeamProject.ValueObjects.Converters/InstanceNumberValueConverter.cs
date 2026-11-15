using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class InstanceNumberValueConverter : ValueConverter<InstanceNumber, int>
    {
        public InstanceNumberValueConverter() : base(x => x.Value, x => new InstanceNumber(x))
        {
        }
    }
}
