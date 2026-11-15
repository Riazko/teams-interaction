namespace TeamProject.Domain.ValueObjects.User
{
    [Flags]
    public enum UserPermissions
    {
        /// <summary>
        /// Нет особых разрешений
        /// </summary>
        None = 0,

        /// <summary>
        /// Право просмотра любых данных
        /// </summary>
        Reader = 1,

        /// <summary>
        /// Право изменения любых данных (без нарушения бизнес-логики)
        /// </summary>
        Writer = 2,

        /// <summary>
        /// Доступ в консоль администратора
        /// </summary>
        Admin = 4,
    }
}
