namespace TeamProject.Infrastructure.Auth.RegularUsers
{
    internal interface IAuthenticatedUserInitializer
    {
        /// <summary>
        /// Инизиализация аутентифицированного пользователя на основе данных токена авторизации
        /// </summary>
        /// <remarks>
        /// Вернет true при успешном нахождении аутентифицированного пользователя в БД
        /// </remarks>
        Task<bool> InitializeAsync(CancellationToken cancellationToken = default);
    }
}
