namespace TeamProject.Modules.Users.Grains.SystemUser
{
    [GenerateSerializer]
    internal class SystemUserState
    {
        /// <summary>
        /// Хэш пароля
        /// </summary>
        [Id(0)]
        public string PasswordHash { get; set; } = null!;
    }
}
