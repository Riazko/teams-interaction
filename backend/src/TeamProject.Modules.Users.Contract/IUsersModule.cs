using System.Collections.Immutable;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Commands;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Modules.Users.Contract
{
    public interface IUsersModule
    {
        /// <summary>
        /// Проверить аутентификацию обычного пользователя и вернуть его сущность при успехе
        /// </summary>
        Task<AuthenticatedPerson?> AuthenticateRegularUserAsync(Guid accountGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Проверить аутентификацию системного пользователя
        /// </summary>
        Task<bool> AuthenticateSystemUserAsync(string username, string password, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить сведения о пользователе по его идентификатору
        /// </summary>
        Task<IPersonDetails?> GetPersonByGuidAsync(UserGuid userGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать нового пользователя
        /// </summary>
        Task<IPersonDetails?> CreateUserAsync(CreateUserCommand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Поиск пользователей
        /// </summary>
        Task<(int Total, IEnumerable<IPersonDetails> Items)> FindUsersAsync(string? searchTerm, Pagination pagination, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить данные пользователя из пакета lk-connect
        /// </summary>
        Task<bool> UpdateUserAsync(UpdateUserComand command, CancellationToken cancellationToken = default);

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        Task<UserGuid> GetOrCreateAsync(UserGuid personId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        Task<UserGuid> GetOrCreateAsync(AccountName username, CancellationToken cancellationToken = default);

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        Task<UserGuid> GetOrCreateAsync(StudentId studentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        Task<UserGuid> GetOrCreateAsync(TeacherKey teacherId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Прямой доступ к сущности пользователя/персоны
        /// </summary>
        IPerson GetPerson(UserGuid personId);

        /// <summary>
        /// Получить сведения об настроенных имперсонациях
        /// </summary>
        Task<ImmutableDictionary<UserGuid, UserGuid>> GetImpersonationsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Включить настройку имперсонации для пользователя (пользователь будет работать в системе от чужого имени)
        /// </summary>
        Task EnableImpersonationAsync(UserGuid userGuid, UserGuid impersonationGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Отключить имперсонацию для пользователя (пользователь снова станет работать в системе под своей учетной записью)
        /// </summary>
        Task DisableImpersonationAsync(UserGuid userGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать системного пользователя
        /// </summary>
        Task CreateSystemUserAsync(string username, string password, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить идентификатор пользователя по коду приглашения
        /// </summary>
        Task<UserGuid?> GetUserIdByInvitationCodeAsync(string invitationCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать (получить) аккаунт в GitLab для заданного пользователя
        /// </summary>
        Task<GitLabUserId?> CreateGitLabAccountForUserAsync(UserGuid userGuid, CancellationToken cancellationToken = default);
    }
}
