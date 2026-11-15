using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class InstanceIdValueConverter : ValueConverter<InstanceId, Guid>
    {
        public InstanceIdValueConverter() : base(x => x.Value, x => new InstanceId(x))
        {
        }
    }
}
