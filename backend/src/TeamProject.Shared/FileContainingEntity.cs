
namespace TeamProject.Shared
{
    /// <summary>
    /// Сущность, содержащая загруженные файлы
    /// </summary>
    public abstract class FileContainingEntity : Entity, IFileContainingEntity
    {
        protected readonly Dictionary<string, byte[]> filesForCreation = [];
        protected readonly List<string> filesForDeletion = [];

        public void AddFileForCreation(string relativePath, byte[] content)
        {
            filesForCreation.Add(relativePath, content);
        }

        public void AddFileForDeletion(string relativePath)
        {
            filesForDeletion.Add(relativePath);
        }

        /// <summary>
        /// Получить сведения о создаваемых файлах
        /// </summary>
        public IReadOnlyDictionary<string, byte[]> GetFilesForCreation() => filesForCreation.AsReadOnly();

        /// <summary>
        /// Получить сведения об удаляемых файлах
        /// </summary>
        public IReadOnlyCollection<string> GetFilesForDeletion() => filesForDeletion.AsReadOnly();

        /// <summary>
        /// Очистить перечень файлов для сохранения
        /// </summary>
        public void ClearFilesForCreation() => filesForCreation.Clear();

        /// <summary>
        /// Очистить перечень файлов для удаления
        /// </summary>
        public void ClearFilesForDeletion() => filesForDeletion.Clear();
    }
}
