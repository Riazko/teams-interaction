namespace TeamProject.Domain.ValueObjects.Project
{
    /// <summary>
    /// Категории проекта (цифровой, социальный, УМНОЦ)
    /// Не путать с категорией проекта (теоретический/прикладной)
    /// </summary>
    [Flags]
    public enum ProjectCategories
    {
        None = 0,

        /// <summary>
        /// Проект цифрового развития
        /// </summary>
        Digital = 1,

        /// <summary>
        /// Социально значимый проект
        /// </summary>
        Social = 2,

        /// <summary>
        /// УМНОЦ
        /// </summary>
        Umnots = 4,

        /// <summary>
        /// Устойчивое развитие
        /// </summary>
        Development = 8,
    }
}
