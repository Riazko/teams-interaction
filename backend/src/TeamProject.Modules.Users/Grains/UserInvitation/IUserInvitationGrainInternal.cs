using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Grains.UserInvitation
{
    /// <summary>
    /// Служебный интерфейс для IUserInvitationGrain 
    /// </summary>
    internal interface IUserInvitationGrainInternal : IGrainWithStringKey
    {
        /// <summary>
        /// Привязать приглашение к пользователю
        /// </summary>
        /// <returns>
        /// <list type="table">
        /// <item>
        /// <term>true</term>
        /// <description>Успешное выполнение</description>
        /// </item>
        /// <item>
        /// <term>false</term>
        /// <description>Этот код уже зарезервирован за другим пользователем</description>
        /// </item>
        /// </list>
        /// </returns>
        Task<bool> TrySetUserId(UserGuid userGuid);
    }
}
