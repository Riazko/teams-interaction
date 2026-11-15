namespace TeamProject.Infrastructure.Orleans.Storages.Postgres.Configurator
{
    /// <summary>
    /// Сервис для получения настроек хранения состояния "зерен" на этапе до запуска хранилища
    /// </summary>
    public interface IGrainScanner
    {
        /// <summary>
        /// Получить соответствие типов "зерен" и примитивного C# типа их первичных ключей
        /// </summary>
        IReadOnlyDictionary<Type, Type> GetPrimaryKeyTypes(string storageName);

        /// <summary>
        /// Получить соответствие типов "зерен" и коллекции имен их хранимых состояний
        /// </summary>
        IReadOnlyDictionary<Type, IEnumerable<string>> GetStateNames(string storageName);
    }
}
