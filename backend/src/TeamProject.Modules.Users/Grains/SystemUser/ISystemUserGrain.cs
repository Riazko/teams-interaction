namespace TeamProject.Domain.Grains.Contract.Features.SystemUsers
{
    /// <summary>
    /// Системный пользователь
    /// </summary>
    [Alias("SystemUser")]
    public interface ISystemUserGrain : IGrainWithStringKey
    {
        /// <summary>
        /// Аутентификация системного пользователя
        /// </summary>
        Task<bool> ValidatePassword(string password);

        /// <summary>
        /// Задать системному пользователю новый пароль
        /// </summary>
        Task SetPassword(string password);

        /// <summary>
        /// Удалить системного пользователя с логином <paramref name="username"/>
        /// </summary>
        Task DeleteSystemUser(string username);
    }
}
