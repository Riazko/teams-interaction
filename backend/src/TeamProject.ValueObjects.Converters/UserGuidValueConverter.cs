using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class UserGuidValueConverter : ValueConverter<UserGuid, Guid>
    {
        public UserGuidValueConverter() : base(x => x.Value, x => new UserGuid(x))
        {
        }
    }
}
