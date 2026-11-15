using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TeamProject.Infrastructure.Orleans.Storage
{
    public class EntityVersionValueConverter : ValueConverter<EntityVersion, long>
    {
        public EntityVersionValueConverter() : base(x => x.Value, x => new(x))
        {
        }
    }
}
