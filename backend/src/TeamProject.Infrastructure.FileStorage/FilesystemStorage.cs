using System.Security.Cryptography;
using System.Text;
using TeamProject.Platform.FileStorage;

namespace TeamProject.Infrastructure.FileStorage
{
    /// <summary>
    /// Реализация файлового хранилища на базе файловой системы сервера
    /// </summary>
    internal class FilesystemStorage : IFileStorage
    {
        /// <summary>
        /// Максимальное количество попыток генерации уникального имени файла
        /// </summary>
        private const int MAX_ATTEMPTS_TO_GENERATE_UNIQUE_FILE_NAME = 50;

        /// <summary>
        /// Абсолютный путь к корневому каталогу хранилища файлов
        /// </summary>
        private readonly string absoluteRootPath;

        /// <summary>
        /// Относительный URL корневого каталога хранилища файлов
        /// </summary>
        private readonly string relativeRootUrl = "/media"; // TODO: убрать хардкод, вынести настройку в переменные окружения, добавить в конструктор проверку на наличие слэша в начале строки

        /// <summary>
        /// Абсолютный URL сервера
        /// </summary>
        private readonly Uri serverAddress;


        public FilesystemStorage(IFilesystemStorageSettings settings)
        {
            try
            {
                serverAddress = new Uri(EnsureTrailingSlash(settings.BaseUrl), UriKind.Absolute);

                absoluteRootPath = NormalizePath(settings.RootPath);

                if (!Directory.Exists(absoluteRootPath))
                {
                    throw new FilesystemFileStorageException($"Каталог для хранения файлов [{absoluteRootPath}] не существует");
                }
            }
            catch (Exception ex)
            {
                throw new FilesystemFileStorageException("Ошибка при инициализации файлового хранилища", ex);
            }
        }

        /// <summary>
        /// Получить относительный путь к каталогу для данного вида файлов
        /// </summary>
        private static string GetRelativeDirectoryPath(FileContext context)
        {
            return context switch
            {
                FileContext.Avatars => "userphoto",
                FileContext.Documents => "documents",
                _ => throw new ArgumentException("Неизвестный тип файла с точки зрения бизнес-процессов"),
            };
        }

        #region Interface Implementation

        public Task<bool> ExistsAsync(FileContext context, string filename, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(File.Exists(GetAbsoluteFilePath(context, NormalizeFilename(filename))));
        }

        public Task<Uri> GetRelativeUrl(FileContext context, string filename, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(GetRelativeUriForFile(GetRelativeDirectoryPath(context), NormalizeFilename(filename)));
        }

        public async Task<Uri> GetAbsoluteUrl(FileContext context, string filename, CancellationToken cancellationToken = default)
        {
            var relativeFileUrl = await GetRelativeUrl(context, filename, cancellationToken);

            return new Uri(serverAddress, relativeFileUrl);
        }

        public async Task CreateAsync(FileContext context, string filename, byte[] content, CancellationToken cancellationToken = default)
        {
            var directoryPath = GetAbsoluteDirectoryPath(context);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var filePath = Path.Combine(directoryPath, NormalizeFilename(filename));

            if (File.Exists(filePath))
            {
                throw new FilesystemFileStorageException($"Файл {filename} уже существует");
            }

            await File.WriteAllBytesAsync(filePath, content, cancellationToken);
        }

        public async Task CreateAsync(FileContext context, string filename, Stream stream, CancellationToken cancellationToken = default)
        {
            var directoryPath = GetAbsoluteDirectoryPath(context);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var filePath = Path.Combine(directoryPath, NormalizeFilename(filename));

            if (File.Exists(filePath))
            {
                throw new FilesystemFileStorageException($"Файл {filename} уже существует");
            }

            if (stream.CanSeek)
            {
                stream.Seek(0, SeekOrigin.Begin);
            }

            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true);

            await stream.CopyToAsync(fileStream, cancellationToken);
            await fileStream.FlushAsync(cancellationToken);
        }

        public async Task<string> CreateWithRandomNameAsync(FileContext context, string filename, byte[] content, CancellationToken cancellationToken = default)
        {
            string extension = Path.GetExtension(filename).ToLowerInvariant();

            var directoryPath = GetAbsoluteDirectoryPath(context);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            for (int attempt = 0; attempt < MAX_ATTEMPTS_TO_GENERATE_UNIQUE_FILE_NAME; attempt++)
            {
                string uniqueFilename = string.Concat(GenerateRandomLowCaseString(32), extension);

                string filePath = Path.Combine(directoryPath, uniqueFilename);

                try
                {
                    /*
                     * FileMode.CreateNew нужен для многопоточности
                     * Если файл уже существует (даже если его создал другой поток миллисекунду назад),
                     * ОС выбросит IOException, и файл не будет перезаписан.
                     */

                    using (var fileStream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        await fileStream.WriteAsync(content, cancellationToken);
                        await fileStream.FlushAsync(cancellationToken);
                    }

                    return uniqueFilename;
                }
                catch (IOException)
                {
                    continue; // Файл уже существует, проверяем следующее сгенерированное имя
                }
            }

            throw new FilesystemFileStorageException("Не удалось сгенерировать уникальное имя файла после нескольких попыток");
        }

        public Task DeleteAsync(FileContext context, string filename, CancellationToken cancellationToken = default)
        {
            var filePath = GetAbsoluteFilePath(context, NormalizeFilename(filename));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        #endregion

        /// <summary>
        /// Получить абсолютный путь к каталогу для данного вида файлов
        /// </summary>
        private string GetAbsoluteDirectoryPath(FileContext context) => Path.Combine(absoluteRootPath, GetRelativeDirectoryPath(context));

        /// <summary>
        /// Получить абсолютный путь к файлу
        /// </summary>
        private string GetAbsoluteFilePath(FileContext context, string filename) => Path.Combine(GetAbsoluteDirectoryPath(context), filename);

        #region Static Helpers

        /// <summary>
        /// Прямой слэш
        /// </summary>
        private const char SLASH = '/';

        /// <summary>
        /// Обратный слэш
        /// </summary>
        private const char BACKSLASH = '\\';

        private static string NormalizePath(string path)
        {
            return path
                .Replace(BACKSLASH, Path.DirectorySeparatorChar)
                .Replace(SLASH, Path.DirectorySeparatorChar);
        }

        /// <summary>
        /// Очищает имя файла от случайно добавленных слэшей<br/>
        /// Преобразует имя к нижнему регистру<br/>
        /// Бросает исключение, если имя содержит запрещенные символы
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        private static string NormalizeFilename(string filename)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filename);

            if (filename.IndexOfAny(Path.GetInvalidFileNameChars()) != -1)
            {
                throw new ArgumentException("Имя файла содержит недопустимые символы");
            }

            var cleanFilename = filename
                .TrimStart(SLASH, BACKSLASH)
                .ToLowerInvariant();

            return cleanFilename;
        }

        /// <summary>
        /// Гарантировать наличие завершающего прямого слэша
        /// </summary>
        private static string EnsureTrailingSlash(string url)
        {
            return url.EndsWith(SLASH) ? url : string.Concat(url, SLASH);
        }

        /// <summary>
        /// Преобразует относительный путь к подкаталогу и имя файла в единый относительный Uri<br/>
        /// Ссылка начинается с заданного в конструкторе класса relativeRootUrl
        /// </summary>
        /// <param name="subDirectory">Относительный путь к подкаталогу (например, "avatars" или "2026/05")</param>
        /// <param name="fileName">Имя файла (например, "image.jpg")</param>
        private Uri GetRelativeUriForFile(string? subDirectory, string fileName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

            // Замена Windows-слешей на веб-слеши и очистка от ведущих/замыкающих слешей
            string cleanSubDir = (subDirectory ?? string.Empty)
                .Replace(BACKSLASH, SLASH)
                .Trim(SLASH, BACKSLASH);

            // Очистка имени файла от ведущих слешей
            string cleanFileName = fileName.TrimStart(SLASH, BACKSLASH);

            // Собираем массив только из непустых частей пути
            var pathSegments = new List<string>
            {
                relativeRootUrl.Trim(SLASH),
            };

            if (!string.IsNullOrEmpty(cleanSubDir))
            {
                pathSegments.Add(cleanSubDir);
            }

            pathSegments.Add(cleanFileName);

            // Объединяем через веб-слеш и возвращаем чистый относительный Uri
            string combinedPath = string.Concat(SLASH, string.Join(SLASH, pathSegments));

            return new Uri(combinedPath, UriKind.Relative);
        }

        /// <summary>
        /// Генерация криптографически стойкой случайной строки (латиница и цифры в нижнем регистре) заданной длины
        /// </summary>
        private static string GenerateRandomLowCaseString(int length)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
            var result = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                // Используем RandomNumberGenerator для безопасности в многопоточности вместо обычного Random
                int index = RandomNumberGenerator.GetInt32(chars.Length);

                result.Append(chars[index]);
            }

            return result.ToString();
        }

        #endregion

        #region Exceptions

        /// <summary>
        /// Исключение при работе с файловым хранилищем на базе файловой системы сервера
        /// </summary>
        public class FilesystemFileStorageException : Exception
        {
            public FilesystemFileStorageException() : base() { }

            public FilesystemFileStorageException(string message) : base(message) { }

            public FilesystemFileStorageException(string message, Exception innerException) : base(message, innerException) { }
        }

        #endregion
    }
}
