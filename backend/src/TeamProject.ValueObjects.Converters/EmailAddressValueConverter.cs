using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class EmailAddressValueConverter : ValueConverter<EmailAddress, string>
    {
        public EmailAddressValueConverter() : base(x => x.Value, x => EmailAddress.From(x, false))
        {
        }
    }
}
