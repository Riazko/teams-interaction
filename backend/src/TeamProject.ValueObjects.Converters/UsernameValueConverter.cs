using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class UsernameValueConverter : ValueConverter<AccountName, string>
    {
        public UsernameValueConverter() : base(x => x.Value, x => new AccountName(x))
        {
        }
    }
}
