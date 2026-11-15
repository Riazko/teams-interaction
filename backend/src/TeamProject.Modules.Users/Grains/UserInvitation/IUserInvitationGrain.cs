using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Grains.UserInvitation
{
    /// <summary>
    /// Механизм генерации одноразовых кодов для приглашения пользователей в боты для мессенджеров<br/>
    /// Коды имеют заданный срок действия, после чего самоуничтожаются
    /// </summary>
    [Alias("UserInvitation")]
    public interface IUserInvitationGrain : IGrainWithStringKey
    {
        /// <summary>
        /// Получить идентификатор пользователя, а затем деактивировать этот код
        /// </summary>
        Task<UserGuid> GetUserIdAndDeactivateCode();
    }
}
