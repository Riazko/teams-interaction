using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Organization;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class OrganizationIdValueConverter : ValueConverter<OrganizationId, Guid>
    {
        public OrganizationIdValueConverter() : base(x => x.Value, x => new OrganizationId(x))
        {
        }
    }
}
