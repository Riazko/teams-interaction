using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Users.Contract.Models;

namespace TeamProject.Integrations.Users.Contract
{
    public interface IUserService
    {
        /// <summary>
        /// Получить информацию о пользователе по идентификатору учетной записи
        /// </summary>
        public Task<IExternalUser?> GetUserByIdAsync(string username, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить информацию о пользователе по идентификатору студента
        /// </summary>
        public Task<IExternalUser?> GetUserByStudentIdAsync(string studentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Найти гуиды учеток по логинам
        /// </summary>
        public Task<Dictionary<AccountName, UserGuid>> GetUserGuidByAccountNamesAsync(IEnumerable<AccountName> usernames, CancellationToken cancellationToken = default);
    }
}
