namespace TeamProject.Infrastructure.Orleans.Storage
{
    /// <summary>
    /// Хранилище типизированного состояния зерна (Grain State) Orleans
    /// </summary>
    public interface ITypedGrainStateStorage<TState> where TState : class
    {
        /// <summary>
        /// Прочитать стейт грейна
        /// </summary>
        Task ReadStateAsync(GrainId grainId, IGrainState<TState> grainState, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сохранить стейт грейна
        /// </summary>
        Task WriteStateAsync(GrainId grainId, IGrainState<TState> grainState, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удалить стейт грейна
        /// </summary>
        Task ClearStateAsync(GrainId grainId, IGrainState<TState> grainState, CancellationToken cancellationToken = default);
    }
}
