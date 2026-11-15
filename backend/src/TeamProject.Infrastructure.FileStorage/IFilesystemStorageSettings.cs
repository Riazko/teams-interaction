namespace TeamProject.Infrastructure.FileStorage
{
    public interface IFilesystemStorageSettings
    {
        /// <summary>
        /// Базовый URL
        /// </summary>
        string BaseUrl { get; }

        /// <summary>
        /// Путь к корневому каталогу
        /// </summary>
        string RootPath { get; }
    }
}
