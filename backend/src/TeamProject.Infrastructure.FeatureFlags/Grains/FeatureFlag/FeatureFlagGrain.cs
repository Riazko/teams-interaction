using TeamProject.Infrastructure.FeatureFlags.Storage;

namespace TeamProject.Infrastructure.FeatureFlags.Grains.FeatureFlag
{
    internal class FeatureFlagGrain(
        [PersistentState(nameof(FeatureFlagState), FeatureFlagGrainStorage.NAME)] IPersistentState<FeatureFlagState> grainState) : Grain, IFeatureFlagGrain
    {
        public Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(grainState.State.IsEnabled);
        }

        public async Task EnableAsync(CancellationToken cancellationToken = default)
        {
            if (!grainState.State.IsEnabled)
            {
                grainState.State.IsEnabled = true;

                await grainState.WriteStateAsync(cancellationToken);
            }
        }

        public async Task DisableAsync(CancellationToken cancellationToken = default)
        {
            if (grainState.State.IsEnabled)
            {
                grainState.State.IsEnabled = false;

                await grainState.WriteStateAsync(cancellationToken);
            }
        }

        public Task<string> GetDescriptionAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(grainState.State.Description);
        }

        public async Task SetDescriptionAsync(string description, CancellationToken cancellationToken = default)
        {
            if (grainState.State.Description != description)
            {
                grainState.State.Description = description;

                await grainState.WriteStateAsync(cancellationToken);
            }
        }
    }
}
