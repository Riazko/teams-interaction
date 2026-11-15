namespace TeamProject.Platform.FeatureFlags
{
    /// <summary>
    /// Фиче-флаги
    /// </summary>
    public interface IFeatureFlags
    {
        /// <summary>
        /// Проверить, активна ли заданная "фича"
        /// </summary>
        Task<bool> IsEnabledAsync(string id, CancellationToken cancellationToken = default);
    }
}
