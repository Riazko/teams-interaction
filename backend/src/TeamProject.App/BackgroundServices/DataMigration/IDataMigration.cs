namespace TeamProject.App.BackgroundServices.DataMigration
{
    /// <summary>
    /// Миграция данных
    /// </summary>
    public interface IDataMigration
    {
        string Id { get; }

        /// <summary>
        /// Выполнить миграцию данных
        /// </summary>
        Task<bool> ExecuteAsync(CancellationToken cancellationToken);
    }
}
