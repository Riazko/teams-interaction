namespace TeamProject.Infrastructure.FeatureFlags.Grains.FeatureFlag
{
    [GenerateSerializer]
    internal class FeatureFlagState
    {
        [Id(0)]
        public bool IsEnabled { get; set; }

        [Id(1)]
        public string Description { get; set; } = null!;
    }
}
