using System.Diagnostics.CodeAnalysis;

namespace TeamProject.Domain.ValueObjects.Shared
{
    /// <remarks>
    /// Загруженный пользователем файл
    /// </remarks>
    /// <param name="name">Имя файла (с расширением)</param>
    /// <param name="content">Тело файла</param>
    public class UploadedFile(string name, byte[] content)
    {
        public string Name { get; } = name;

        public byte[] Content { get; } = content;

        /// <summary>
        /// Попытаться создать экземпляр класса UploadedFile на основе сериализованных данных
        /// </summary>
        /// <param name="name">Имя файла (с расширением)</param>
        /// <param name="base64content">Кодированное в Base64 тело файла</param>
        /// <param name="file">Созданный файл</param>
        /// <returns>Признак успешности создания экземпляра класса</returns>
        public static bool TryCreateFromBase64String(string name, string base64content, [NotNullWhen(true)] out UploadedFile? file)
        {
            file = null;

            try
            {
                var content = Convert.FromBase64String(base64content);

                file = new(name, content);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
