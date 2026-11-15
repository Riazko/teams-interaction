namespace TeamProject.Platform.FileStorage
{
    /// <summary>
    /// Абстракция для файлового хранилища
    /// </summary>
    /// <remarks>Регистрировать как Transient</remarks>
    public interface IFileStorage
    {
        /// <summary>
        /// Проверка существования файла
        /// </summary>
        /// <param name="context">Тип файла с точки зрения бизнес-логики</param>
        /// <param name="filename">Имя файла с расширением</param>
        Task<bool> ExistsAsync(FileContext context, string filename, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить относительную ссылку на файл
        /// </summary>
        Task<Uri> GetRelativeUrl(FileContext context, string filename, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить абсолютную ссылку на файл
        /// </summary>
        Task<Uri> GetAbsoluteUrl(FileContext context, string filename, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать файл со случайно сгенерированным уникальным именем
        /// </summary>
        /// <param name="context">Тип файла с точки зрения бизнес-логики</param>
        /// <param name="filename">Имя файла с расширением</param>
        /// <param name="content">Тело файла</param>
        /// <returns>Имя созданного файла (с расширением)</returns>
        /// <remarks>
        /// Оригинальное имя файла используется для получения разрешения
        /// </remarks>
        Task<string> CreateWithRandomNameAsync(FileContext context, string filename, byte[] content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать файл
        /// </summary>
        /// <param name="context">Тип файла с точки зрения бизнес-логики</param>
        /// <param name="filename">Имя файла с расширением</param>
        /// <param name="content">Тело файла</param>
        Task CreateAsync(FileContext context, string filename, byte[] content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать файл
        /// </summary>
        /// <param name="context">Тип файла с точки зрения бизнес-логики</param>
        /// <param name="filename">Имя файла с расширением</param>
        /// <param name="stream">Тело файла</param>
        Task CreateAsync(FileContext context, string filename, Stream stream, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удалить файл
        /// </summary>
        /// <param name="context">Тип файла с точки зрения бизнес-логики</param>
        /// <param name="filename">Имя файла с расширением</param>
        Task DeleteAsync(FileContext context, string filename, CancellationToken cancellationToken = default);
    }
}
