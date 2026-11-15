using Microsoft.Extensions.Logging;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Storage;

namespace TeamProject.Modules.Users.Grains.UserInvitation
{
    internal class UserInvitationGrain(
        [PersistentState(nameof(UserInvitationState), UsersGrainStorage.NAME)] IPersistentState<UserInvitationState> persistentState,
        ILogger<UserInvitationGrain> logger) : Grain, IUserInvitationGrain, IUserInvitationGrainInternal
    {
        #region Настройки

        /// <summary>
        /// Время жизни одноразового кода
        /// </summary>
        private static readonly TimeSpan LIFETIME = TimeSpan.FromMinutes(5);

        #endregion

        private IDisposable? timer;

        #region Реализация публичного интерфейса

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">
        /// В случае, если идентификатор пользователя еще не был задан
        /// </exception>
        public async Task<UserGuid> GetUserIdAndDeactivateCode()
        {
            if (persistentState.RecordExists)
            {
                var userId = persistentState.State.UserGuid;

                await SelfDestruction();

                return new(userId);
            }
            else
            {
                throw new InvalidOperationException("Grain State еще не был инициализирован");
            }
        }

        async Task<bool> IUserInvitationGrainInternal.TrySetUserId(UserGuid userGuid)
        {
            if (persistentState.RecordExists)
            {
                return false;
            }

            if (persistentState.State.UserGuid != default)
            {
                return false;
            }

            persistentState.State.UserGuid = userGuid.Value;
            persistentState.State.CreatedAt = DateTime.UtcNow;

            await persistentState.WriteStateAsync();

            return true;
        }

        #endregion

        #region Обработка событий жизненного цикла, подписка на события и их обработка

        public override async Task OnActivateAsync(CancellationToken cancellationToken)
        {
            timer = this.RegisterGrainTimer(OnLifetimeExpired, new GrainTimerCreationOptions
            {
                DueTime = LIFETIME,
                Period = Timeout.InfiniteTimeSpan,
                Interleave = false,
            });

            await base.OnActivateAsync(cancellationToken);
        }

        private async Task OnLifetimeExpired(CancellationToken cancellationToken)
        {
            timer?.Dispose();

            await SelfDestruction(cancellationToken);
        }

        #endregion

        /// <summary>
        /// Самоуничтожение
        /// </summary>
        private async Task SelfDestruction(CancellationToken cancellationToken = default)
        {
            try
            {
                await persistentState.ClearStateAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось очистить БД при самоуничтожении {GrainName} с кодом {GrainId}", nameof(UserInvitationGrain), this.GetPrimaryKeyString());
            }
            finally
            {
                DeactivateOnIdle();
            }

            logger.LogInformation("{GrainName} с кодом {GrainId} самоуничтожился", nameof(UserInvitationGrain), this.GetPrimaryKeyString());
        }
    }
}
