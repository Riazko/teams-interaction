using TeamProject.Infrastructure.FeatureFlags.Grains.FeatureFlag;
using TeamProject.Platform.FeatureFlags;

namespace TeamProject.Infrastructure.FeatureFlags.Implementation
{
    public class FeatureFlagsService(IGrainFactory grainFactory) : IFeatureFlags
    {
        public async Task<bool> IsEnabledAsync(string name, CancellationToken cancellationToken = default)
        {
            try
            {
                var feature = grainFactory.GetGrain<IFeatureFlagGrain>(name);

                return await feature.IsEnabledAsync(cancellationToken);
            }
            catch
            {
                return false;
            }
        }
    }
}
