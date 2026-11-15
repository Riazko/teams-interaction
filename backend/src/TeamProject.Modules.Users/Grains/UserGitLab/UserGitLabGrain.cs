using Microsoft.Extensions.Logging;
using Orleans.Concurrency;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.GitLab.Contract;
using TeamProject.Integrations.GitLab.Contract.Models;
using TeamProject.Integrations.Users.Contract;
using TeamProject.Modules.Users.Grains.Person;

namespace TeamProject.Modules.Users.Grains.UserGitLab
{
    [StatelessWorker]
    internal class UserGitLabGrain(
        IUserService userService,
        IGitLabService gitLabService,
        ILogger<UserGitLabGrain> logger) : Grain, IUserGitLabGrain
    {
         public async Task<GitLabUserId?> CreateGitLabAccountAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(userGuid, cancellationToken);
        }

        private async Task<GitLabUserId?> ExecuteAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Запущен процесс синхронизации учетной записи в GitLab для пользователя [{userId}]", userGuid);

            var user = GrainFactory.GetGrain<IPersonGrain>(userGuid.Value);

            var userDetails = await user.GetDetailsAsync(cancellationToken);

            if (userDetails is not null)
            {
                var emailAddress = await GetUserEmailAddressAsync(userDetails.Account, cancellationToken);

                if (emailAddress is not null)
                {
                    var gitLabUserId = await SyncWithGitLabAsync(userGuid, new GitLabUser()
                    {
                        Username = userDetails.Account,
                        Name = userDetails.FullName,
                        Email = emailAddress,
                    }, cancellationToken);

                    if (gitLabUserId is not null)
                    {
                        var personGrain = GrainFactory.GetGrain<IPersonGrain>(userGuid.Value);

                        await personGrain.UpdateGitLabIdAsync(gitLabUserId, cancellationToken);
                    }
                    return gitLabUserId;
                }
            }
            return null;
        }

        /// <summary>
        /// Получить нередактируемый email пользователя
        /// </summary>
        /// <remarks>
        /// TODO: Брать его из данных пользователя? Можно сэкономить на сетевых запросах
        /// </remarks>
        private async Task<EmailAddress?> GetUserEmailAddressAsync(AccountName username, CancellationToken cancellationToken)
        {
            var extUser = await userService.GetUserByIdAsync(username.Value, cancellationToken);

            if (extUser is null)
            {
                logger.LogError("Не удалось получить данные пользователя [{user}] из внешнего источника", username);
                return null;
            }

            if (extUser.EmailAddress is null)
            {
                logger.LogError("Внешний источник данных вернул пустой email-адрес пользователя [{user}]", username);
                return null;
            }

            return new EmailAddress(extUser.EmailAddress);
        }

        /// <summary>
        /// Выполнить обмен данными с GitLab
        /// </summary>
        private async Task<GitLabUserId?> SyncWithGitLabAsync(UserGuid userGuid, GitLabUser gitLabUser, CancellationToken cancellationToken = default)
        {
            GitLabUserId? gitLabUserId = await CheckGitLabUserExistenceAsync(gitLabUser.Username, cancellationToken);

            if (gitLabUserId is not null)
            {
                await UpdateGitLabUserAsync(userGuid, gitLabUserId, gitLabUser, cancellationToken);
            }
            else
            {
                gitLabUserId = await CreateGitLabUserAsync(userGuid, gitLabUser, cancellationToken);
            }

            return gitLabUserId;
        }

        /// <summary>
        /// Проверить существование учетной записи в GitLab
        /// </summary>
        /// <returns>
        /// Идентификатор найденной учетной записи, либо <strong>null</strong> при ее отсутствии
        /// </returns>
        private async Task<GitLabUserId?> CheckGitLabUserExistenceAsync(AccountName username, CancellationToken cancellationToken = default)
        {
            try
            {
                return await gitLabService.GetUserAsync(username, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при попытке проверить существование пользователя [{username}] в GitLab", username);
            }
            return null;
        }

        private async Task UpdateGitLabUserAsync(UserGuid userGuid, GitLabUserId gitLabUserId, GitLabUser gitLabUser, CancellationToken cancellationToken = default)
        {
            try
            {
                await gitLabService.UpdateUserAsync(gitLabUserId, gitLabUser, cancellationToken);

                logger.LogInformation("Для пользователя [{userId}] был успешно обновлен аккаунт #{gitLabUserId} в GitLab", userGuid, gitLabUserId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обновить аккаунт в GitLab для пользователя [{userId}]", userGuid);
            }
        }

        private async Task<GitLabUserId?> CreateGitLabUserAsync(UserGuid userGuid, GitLabUser gitLabUser, CancellationToken cancellationToken = default)
        {
            try
            {
                var gitLabUserId = await gitLabService.CreateUserAsync(gitLabUser, cancellationToken);

                logger.LogInformation("Для пользователя [{userId}] был успешно создан аккаунт #{gitLabUserId} в GitLab", userGuid, gitLabUserId);

                return gitLabUserId;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось создать аккаунт в GitLab для пользователя [{userId}]", userGuid);
            }
            return null;
        }
    }
}
