using System.Collections.Concurrent;
using TeamProject.Infrastructure.FeatureFlags.Grains.FeatureFlag;
using TeamProject.Platform.FeatureFlags;

namespace TeamProject.Infrastructure.FeatureFlags.Implementation
{
    internal class FeatureRegistry(IGrainFactory grainFactory) : IFeatureRegistry
    {
        private readonly ConcurrentDictionary<string, string> features = [];

        public IEnumerable<string> GetFeatureNames() => features.Keys.AsEnumerable();

        public Task Add(string id, string description)
        {
            features.TryAdd(id, description);

            return Task.CompletedTask;
        }

        public async Task Add(FeatureDescriptor featureDescriptor)
        {
            await Add(featureDescriptor.Id, featureDescriptor.Description);
        }

        public async Task<IEnumerable<FeatureDetails>> GetFeaturesAsync(CancellationToken cancellationToken = default)
        {
            var mapTasks = features.Select(async feature =>
            {
                var featureGrain = grainFactory.GetGrain<IFeatureFlagGrain>(feature.Key);

                var isEnabled = await featureGrain.IsEnabledAsync(cancellationToken);

                return new FeatureDetails(feature.Key, feature.Value, isEnabled);
            });

            return await Task.WhenAll(mapTasks);
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            foreach (var (name, description) in features)
            {
                var feature = grainFactory.GetGrain<IFeatureFlagGrain>(name);

                await feature.SetDescriptionAsync(description, cancellationToken);
            }
        }

        public async Task EnableAsync(string name, CancellationToken cancellationToken = default)
        {
            var feature = grainFactory.GetGrain<IFeatureFlagGrain>(name);

            await feature.EnableAsync(cancellationToken);
        }
        
        public async Task DisableAsync(string name, CancellationToken cancellationToken = default)
        {
            var feature = grainFactory.GetGrain<IFeatureFlagGrain>(name);

            await feature.DisableAsync(cancellationToken);
        }
    }
}
