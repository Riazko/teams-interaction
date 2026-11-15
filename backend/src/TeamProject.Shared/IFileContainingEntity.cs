namespace TeamProject.Shared
{
    interface IFileContainingEntity
    {
        /// <summary>
        /// Получить сведения о создаваемых файлах
        /// </summary>
        public IReadOnlyDictionary<string, byte[]> GetFilesForCreation();

        /// <summary>
        /// Получить сведения об удаляемых файлах
        /// </summary>
        public IReadOnlyCollection<string> GetFilesForDeletion();

        /// <summary>
        /// Очистить перечень файлов для сохранения
        /// </summary>
        public void ClearFilesForCreation();

        /// <summary>
        /// Очистить перечень файлов для удаления
        /// </summary>
        public void ClearFilesForDeletion();
    }
}
