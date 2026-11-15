using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Grains.UserExternalSource
{
    /// <summary>
    /// Отвечает за получение данных о пользователе из внешней системы (lk-user)
    /// </summary>
    public interface IUserExternalSourceGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Запланировать обновление данных о пользователе, запросив их из внешней системы.<br/>
        /// При их успешном получении будет сгенерировано событие, на которое подписан грейн пользователя.
        /// </summary>
        Task EnqueueUserUpdateAsync(UserGuid userId, CancellationToken cancellationToken = default);
    }
}
