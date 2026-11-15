using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ThematicGroupIdValueConverter : ValueConverter<ThematicGroupId, int>
    {
        public ThematicGroupIdValueConverter() : base(x => x.Value, x => new ThematicGroupId(x))
        {
        }
    }
}
