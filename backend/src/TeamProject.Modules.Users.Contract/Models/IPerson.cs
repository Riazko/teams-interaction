using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Contract.Models
{
    /// <summary>
    /// Персона (являющийся пользователем системы человек)
    /// </summary>
    public interface IPerson
    {
        /// <summary>
        /// Реальна ли сущность (т.е. хранится ли в БД?)
        /// </summary>
        Task<bool> ExistsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить данные пользователя
        /// </summary>
        Task<PersonDetails> GetDetailsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Заменить файл аватарки
        /// </summary>
        Task UploadAvatarAsync(string name, byte[] content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удалить аватарку
        /// </summary>
        Task DeleteAvatarAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить контактную информацию
        /// </summary>
        Task SetContactsAsync(EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сгенерировать одноразовый код для подключения к боту
        /// </summary>
        /// <remarks>
        /// Будьте внимательны! Повторный вызов метода уничтожит предыдущий код, даже если у него еще не закончился срок действия.
        /// </remarks>
        Task<string> GenerateInvitationCodeAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Назначить глобальные разрешения
        /// </summary>
        Task SetPermissionsAsync(UserPermissions permissions, CancellationToken cancellationToken = default);

        /// <summary>
        /// Закрыть окно приглашения в телеграм-бот
        /// </summary>
        Task CloseBotModalAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Закрыть окно объявления
        /// </summary>
        Task CloseAdvertAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Запланировать обновление данных
        /// </summary>
        Task EnqueueUpdateAsync(CancellationToken cancellationToken = default);
    }
}
