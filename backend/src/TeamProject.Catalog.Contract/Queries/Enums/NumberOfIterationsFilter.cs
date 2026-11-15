namespace TeamProject.Catalog.Contract.Queries.Enums
{
    /// <summary>
    /// Варианты для фильтра по количеству итераций
    /// </summary>
    [Flags]
    public enum NumberOfIterationsFilter
    {
        /// <summary>
        /// Итерации отсутствуют
        /// </summary>
        Zero = 1,

        /// <summary>
        /// Одна
        /// </summary>
        One = 2,

        /// <summary>
        /// Две
        /// </summary>
        Two = 4,

        /// <summary>
        /// Три и более
        /// </summary>
        ThreeAndMore = 8,
    };
}
