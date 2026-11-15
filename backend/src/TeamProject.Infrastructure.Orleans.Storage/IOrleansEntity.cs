namespace TeamProject.Infrastructure.Orleans.Storage
{
    public interface IOrleansEntity
    {
        /// <summary>
        /// Дата и время создания
        /// </summary>
        public DateTime CreatedAt { get; }

        /// <summary>
        /// Дата и время последнего изменения
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Версия (каждое сохранение увеличивает версию)
        /// </summary>
        public EntityVersion Version { get; set; }
    }
}
