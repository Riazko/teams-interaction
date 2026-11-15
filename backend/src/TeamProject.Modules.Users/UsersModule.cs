using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Immutable;
using TeamProject.Domain.Grains.Contract.Features.SystemUsers;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Users.Contract;
using TeamProject.Modules.Teachers.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Commands;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Modules.Users.Data;
using TeamProject.Modules.Users.Grains.Person;
using TeamProject.Modules.Users.Grains.UserGitLab;
using TeamProject.Modules.Users.Grains.UserImpersonation;
using TeamProject.Platform.FileStorage;

namespace TeamProject.Modules.Users
{
    internal class UsersModule(
        IServiceProvider serviceProvider,
        IGrainFactory grainFactory,
        IFileStorage fileStorage,
        IUserService userService,
        ILogger<UsersModule> logger) : IUsersModule
    {
        #region Аутентификация

        public async Task<AuthenticatedPerson?> AuthenticateRegularUserAsync(Guid accountGuid, CancellationToken cancellationToken = default)
        {
            var realUserGuid = new UserGuid(accountGuid);
            var impersonationsGrain = grainFactory.GetGrain<IUserImpersonationGrain>(Guid.Empty);

            try
            {
                var originalPerson = GetPerson(realUserGuid);

                if (await impersonationsGrain.HasImpersonationAsync(realUserGuid, cancellationToken))
                {
                    
                    var person = GetPerson(await impersonationsGrain.GetImpersonatedUserIdAsync(realUserGuid, cancellationToken));

                    return new AuthenticatedPerson(person, originalPerson);
                }
                else
                {
                    return new AuthenticatedPerson(originalPerson, null);
                }
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> AuthenticateSystemUserAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            return await grainFactory
                .GetGrain<ISystemUserGrain>(username)
                .ValidatePassword(password);
        }

        #endregion

        public async Task<IPersonDetails?> GetPersonByGuidAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            var personGrain = grainFactory.GetGrain<IPersonGrain>(userGuid.Value);

            if (await personGrain.ExistsAsync(cancellationToken))
            {
                return await personGrain.GetDetailsAsync(cancellationToken);
            }
            return null;
        }

        public async Task<(int Total, IEnumerable<IPersonDetails> Items)> FindUsersAsync(string? searchTerm, Pagination pagination, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var query = dbContext.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x => EF.Functions.ILike(x.FullName, $"%{searchTerm.Trim()}%"));
            }

            var total = await query.CountAsync(cancellationToken);

            var entities = await query
                .OrderBy(x => x.FullName)
                .Skip(pagination.Skip)
                .Take(pagination.PageSize)
                .ToListAsync(cancellationToken);

            var items = await Task.WhenAll(entities.Select(async s =>
            {
                var avatarUrl = await s.GetAvatarUriAsync(fileStorage, cancellationToken);

                return new PersonDetails(s.Id, s.UserGuid, s.Account, s.FullName, avatarUrl, s.PhoneNumber, s.EmailAddress, s.ExternalEmailAddress, s.TeacherKey, s.GitLabId, s.Permissions, s.IsExternal);
            }));

            return (total, items);
        }

        public async Task<IPersonDetails?> CreateUserAsync(CreateUserCommand command, CancellationToken cancellationToken = default)
        {
            var personGrain = grainFactory.GetGrain<IPersonGrain>(command.Id.Value);

            IPersonDetails? personDetails;
            try
            {
                await personGrain.CreateAsync(command.FullName, command.Account, command.TeacherKey, cancellationToken);
            }
            finally
            {
                personDetails = await personGrain.GetDetailsAsync(cancellationToken);
            }

            return personDetails;
        }

        public async Task<bool> UpdateUserAsync(UpdateUserComand command, CancellationToken cancellationToken = default)
        {
            try
            {
                await grainFactory
                    .GetGrain<IPersonGrain>(command.UserGuid.Value)
                    .UpdateAsync(command.FullName, command.EmailAddress, command.PhoneNumber, cancellationToken);

                return true;
            }
            catch
            {
                logger.LogError("При попытке обновления данных пользователя [{UserId}] произошла ошибка", command.UserGuid);

                return false;
            }
        }

        public IPerson GetPerson(UserGuid personId) => grainFactory.GetGrain<IPersonGrain>(personId.Value);

        #region Имперсонация

        public async Task<ImmutableDictionary<UserGuid, UserGuid>> GetImpersonationsAsync(CancellationToken cancellationToken = default)
        {
            var impersonations = await grainFactory
                .GetGrain<IUserImpersonationGrain>(Guid.Empty)
                .GetImpersonationsAsync(cancellationToken);

            return impersonations
                .ToDictionary(x => new UserGuid(x.Key), x => new UserGuid(x.Value))
                .ToImmutableDictionary();
        }

        /// <summary>
        /// Включить настройку имперсонации для пользователя (пользователь будет работать в системе от чужого имени)
        /// </summary>
        public async Task EnableImpersonationAsync(UserGuid userGuid, UserGuid impersonationGuid, CancellationToken cancellationToken = default)
        {
            await grainFactory
                .GetGrain<IUserImpersonationGrain>(Guid.Empty)
                .EnableImpersonationAsync(userGuid, impersonationGuid, cancellationToken);
        }

        /// <summary>
        /// Отключить имперсонацию для пользователя (пользователь снова станет работать в системе под своей учетной записью)
        /// </summary>
        public async Task DisableImpersonationAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            await grainFactory
                .GetGrain<IUserImpersonationGrain>(Guid.Empty)
                .DisableImpersonationAsync(userGuid, cancellationToken);
        }

        #endregion

        #region Управление системными пользователями

        public async Task CreateSystemUserAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            await grainFactory
                .GetGrain<ISystemUserGrain>(username)
                .SetPassword(password);
        }

        #endregion

        #region Создание сущностей при импорте данных

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        public async Task<UserGuid> GetOrCreateAsync(UserGuid personId, CancellationToken cancellationToken = default)
        {
            var personGrain = grainFactory.GetGrain<IPersonGrain>(personId.Value);

            if (!await personGrain.ExistsAsync(cancellationToken))
            {
                var userData = await userService.GetUserByIdAsync(personId.ToString(), cancellationToken) ?? throw new ApplicationException($"Пользователь [{personId}] отсутствует в lk-user");

                await personGrain.CreateAsync(userData.PersonName, new AccountName(userData.Username), null, cancellationToken);
            }

            return personId;
        }

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        public async Task<UserGuid> GetOrCreateAsync(AccountName username, CancellationToken cancellationToken = default)
        {
            return await GetOrCreateAsync(username, null, cancellationToken);
        }

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        public async Task<UserGuid> GetOrCreateAsync(StudentId studentId, CancellationToken cancellationToken = default)
        {
            var userData = await userService.GetUserByStudentIdAsync(studentId.Value, cancellationToken) ?? throw new ApplicationException($"Student [{studentId}] not found");

            return await GetOrCreateAsync(new UserGuid(userData.PersonId), cancellationToken);
        }

        /// <summary>
        /// Найти либо создать нового пользователя
        /// </summary>
        public async Task<UserGuid> GetOrCreateAsync(TeacherKey teacherId, CancellationToken cancellationToken = default)
        {
            var teacherGrain = grainFactory.GetGrain<ITeacherGrain>(teacherId.Value);

            var teacher = await teacherGrain.GetAsync(cancellationToken);

            if (teacher.UserId is null)
            {
                throw new ApplicationException($"У преподавателя [{teacherId}] не указан guid учетной записи");
            }

            return await GetOrCreateAsync(new AccountName(teacher.UserId.ToString()), teacherId, cancellationToken);
        }

        private async Task<UserGuid> GetOrCreateAsync(AccountName username, TeacherKey? teacherKey, CancellationToken cancellationToken = default)
        {
            var userData = await userService.GetUserByIdAsync(username.ToString(), cancellationToken) ?? throw new ApplicationException($"Пользователь [{username}] отсутствует в lk-user");

            var userGuid = userData.PersonId;

            var personGrain = grainFactory.GetGrain<IPersonGrain>(userGuid);

            if (!await personGrain.ExistsAsync(cancellationToken))
            {
                await personGrain.CreateAsync(userData.PersonName, username, teacherKey, cancellationToken);

                if (userData.EmailAddress is not null || userData.IsExternal)
                {
                    EmailAddress? emailAddress = string.IsNullOrWhiteSpace(userData.EmailAddress) ? null : EmailAddress.From(userData.EmailAddress);

                    await personGrain.UpdateAsync(userData.PersonName, emailAddress, userData.IsExternal, cancellationToken);
                }
            }

            var person = await personGrain.GetDetailsAsync(cancellationToken);

            return person.Guid;
        }

        #endregion

        #region Интеграция с GitLab

        public async Task<GitLabUserId?> CreateGitLabAccountForUserAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            return await grainFactory
                .GetGrain<IUserGitLabGrain>(Guid.Empty)
                .CreateGitLabAccountAsync(userGuid, cancellationToken);
        }

        #endregion

        #region Приглашения пользователей в боты

        Task<UserGuid?> IUsersModule.GetUserIdByInvitationCodeAsync(string invitationCode, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
