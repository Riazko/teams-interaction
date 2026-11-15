using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class PhoneNumberValueConverter : ValueConverter<PhoneNumber, string>
    {
        public PhoneNumberValueConverter() : base(x => x.Value, x => new(x, false))
        {

        }
    }
}
