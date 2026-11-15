using Microsoft.Extensions.Logging;
using Orleans.Concurrency;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Users.Contract;
using TeamProject.Modules.Users.Grains.Person;

namespace TeamProject.Modules.Users.Grains.UserExternalSource
{
    [StatelessWorker(maxLocalWorkers: 1)]
    internal class UserExternalSourceGrain(
        IUserService userService,
        ILogger<UserExternalSourceGrain> logger) : Grain, IUserExternalSourceGrain
    {
        /// <summary>
        /// Семафор для ограничения количества одновременных запросов к внешним системам<br/>
        /// </summary>
        /// <remarks>
        /// <strong>Важно:</strong> семафор влияет только на один Silo, в кластерном режиме возможно придется корректировать лимит запросов<br/>
        /// <strong>TODO:</strong> есть смысл вынести в настройки приложения
        /// </remarks>
        private static readonly SemaphoreSlim semaphore = new(10, 10);

        public Task EnqueueUserUpdateAsync(UserGuid userId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Запрошено обновление данных пользователя [{username}]", userId);

            // Не ждем завершения, задача выполнится в фоне пула .NET
            _ = ExecuteUpdateInBackgroundAsync(userId, cancellationToken);

            return Task.CompletedTask;
        }

        private async Task ExecuteUpdateInBackgroundAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            // Ожидаем слот в пуле. Если слоты заняты, задача просто "спит" в очереди
            await semaphore.WaitAsync(cancellationToken);

            try
            {
                var extUser = await userService.GetUserByIdAsync(userGuid.ToString(), cancellationToken);

                if (extUser is not null)
                {
                    EmailAddress? emailAddress = string.IsNullOrWhiteSpace(extUser.EmailAddress) ? null : EmailAddress.From(extUser.EmailAddress);

                    var personGrain = GrainFactory.GetGrain<IPersonGrain>(userGuid.Value);

                    await personGrain.UpdateAsync(extUser.PersonName, emailAddress, extUser.IsExternal, cancellationToken);
                }
                else
                {
                    logger.LogWarning("Пользователь [{username}] не найден в источнике данных", userGuid);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при фоновом обновлении данных пользователя [{username}]", userGuid);
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}
