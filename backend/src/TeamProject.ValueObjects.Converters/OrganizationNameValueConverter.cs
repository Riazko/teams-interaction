using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class OrganizationNameValueConverter : ValueConverter<Organization.OrganizationName, string>
    {
        public OrganizationNameValueConverter() : base(x => x.Value, x => new Organization.OrganizationName(x))
        {
        }
    }
}
