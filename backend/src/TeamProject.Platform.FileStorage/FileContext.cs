namespace TeamProject.Platform.FileStorage
{
    /// <summary>
    /// Контекст файла (т.е. его назначение внутри этого приложения)
    /// </summary>
    public enum FileContext
    {
        None = 0,

        /// <summary>
        /// Аватарки пользователей
        /// </summary>
        Avatars,

        /// <summary>
        /// Документы
        /// </summary>
        Documents,
    }
}
