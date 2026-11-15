using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.App.Services.EntityUtils
{
    internal class UserDetailsAccessor(IUsersModule usersModule) : IUserDetailsAccessor
    {
        public async Task<PersonDetails> GetAsync(UserGuid id, CancellationToken cancellationToken = default)
        {
            return await usersModule.GetPerson(id).GetDetailsAsync(cancellationToken);
        }
    }
}
