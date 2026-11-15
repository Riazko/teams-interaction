using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Subgroup;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class SubgroupIdValueConverter : ValueConverter<SubgroupId, int>
    {
        public SubgroupIdValueConverter() : base(x => x.Value, x => new SubgroupId(x))
        {
        }
    }
}
