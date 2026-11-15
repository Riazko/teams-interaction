namespace TeamProject.Catalog.Contract.Queries.Enums
{
    /// <summary>
    /// Варианты для фильтра по количеству студентов
    /// </summary>
    [Flags]
    public enum NumberOfStudentsFilter
    {
        /// <summary>
        /// Один
        /// </summary>
        One = 1,

        /// <summary>
        /// Два
        /// </summary>
        Two = 2,

        /// <summary>
        /// От трех до семи (включительно)
        /// </summary>
        ThreeToSeven = 4,

        /// <summary>
        /// Восемь и более
        /// </summary>
        EightAndMore = 8,
    }
}
