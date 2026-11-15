namespace TeamProject.Catalog.Contract.Queries.Enums
{
    /// <summary>
    /// Фильтр по статусу экземпляра проекта
    /// </summary>
    public enum ProjectInstanceStatusFilter
    {
        /// <summary>
        /// Не задан
        /// </summary>
        NotSet,

        /// <summary>
        /// Активный (в процессе выполнения)
        /// </summary>
        Active,

        /// <summary>
        /// Завершенный
        /// </summary>
        Closed,
    }
}
