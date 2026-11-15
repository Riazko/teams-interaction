using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Services
{
    public interface IUserDetailsAccessor
    {
        Task<PersonDetails> GetAsync(UserGuid id, CancellationToken cancellationToken = default);
    }
}
