using Orleans.Concurrency;

namespace TeamProject.Infrastructure.FeatureFlags.Grains.FeatureFlag
{
    [Alias("FeatureFlag")]
    public interface IFeatureFlagGrain : IGrainWithStringKey
    {
        [ReadOnly]
        Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default);

        [ReadOnly]
        Task<string> GetDescriptionAsync(CancellationToken cancellationToken = default);

        Task EnableAsync(CancellationToken cancellationToken = default);

        Task DisableAsync(CancellationToken cancellationToken = default);

        Task SetDescriptionAsync(string description, CancellationToken cancellationToken = default);
    }
}
