namespace TeamProject.Platform.FeatureFlags
{
    /// <summary>
    /// Реестр фиче-флагов
    /// </summary>
    /// <remarks>
    /// Обязательно регистрировать как singleton
    /// </remarks>
    public interface IFeatureRegistry
    {
        /// <summary>
        /// Зарегистрировать "фичу"
        /// </summary>
        /// <param name="id">
        /// Идентификатор
        /// </param>
        /// <param name="description">
        /// Описание
        /// </param>
        Task Add(string id, string description);

        /// <summary>
        /// Зарегистрировать "фичу"
        /// </summary>
        Task Add(FeatureDescriptor feature);

        /// <summary>
        /// Получить все зарегистрированные "фичи"
        /// </summary>
        Task<IEnumerable<FeatureDetails>> GetFeaturesAsync(CancellationToken cancellationToken = default);

        Task EnableAsync(string name, CancellationToken cancellationToken = default);
        Task DisableAsync(string name, CancellationToken cancellationToken = default);
    }
}
