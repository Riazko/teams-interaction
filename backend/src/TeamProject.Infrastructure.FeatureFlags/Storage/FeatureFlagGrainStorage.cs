using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.FeatureFlags.Data;
using TeamProject.Infrastructure.FeatureFlags.Grains.FeatureFlag;
using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Infrastructure.FeatureFlags.Storage
{
    internal class FeatureFlagGrainStorage(IServiceProvider serviceProvider) : IGrainStorage
    {
        public const string NAME = "feature_flag_grain_storage";

        public Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<FeatureFlagState> featureFlagState => ReadStateAsync(grainId, featureFlagState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }

        public Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<FeatureFlagState> featureFlagState => WriteStateAsync(grainId, featureFlagState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }

        public Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<FeatureFlagState> featureFlagState => ClearStateAsync(grainId, featureFlagState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }



        private static string GetEntityId(GrainId grainId)
        {
            return grainId.ToString();
        }

        public async Task ReadStateAsync(GrainId grainId, IGrainState<FeatureFlagState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();

            var entity = await dbContext.FeatureFlags
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == GetEntityId(grainId), cancellationToken: cancellationToken);

            grainState.State = new FeatureFlagState();

            if (entity is not null)
            {
                grainState.State.Description = entity.Description;
                grainState.State.IsEnabled = entity.IsEnabled;

                grainState.ETag = entity.Version.ToString();
                grainState.RecordExists = true;
            }
            else
            {

                grainState.RecordExists = false;
                grainState.ETag = EntityVersion.Initial.ToString();
            }
        }

        public async Task WriteStateAsync(GrainId grainId, IGrainState<FeatureFlagState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();

            var grainStateData = grainState.State;

            if (grainState.RecordExists)
            {
                var version = EntityVersion.FromETag(grainState.ETag);

                var rowsAffected = await dbContext.FeatureFlags
                    .Where(x => x.Id == GetEntityId(grainId))
                    .Where(x => x.Version == version)
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.Description, grainStateData.Description)
                        .SetProperty(p => p.IsEnabled, grainStateData.IsEnabled)
                        .SetProperty(p => p.UpdatedAt, DateTime.UtcNow)
                        .SetProperty(p => p.Version, version.Next),
                        cancellationToken: cancellationToken);

                if (rowsAffected == 0)
                {
                    throw new InconsistentStateException($"Version mismatch for grain {grainId}. Expected version: {grainState.ETag}");
                }

                grainState.ETag = version.Next.ToString();
            }
            else
            {
                dbContext.FeatureFlags.Add(new FeatureFlagEntity(GetEntityId(grainId), grainStateData.Description, grainStateData.IsEnabled));

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            grainState.RecordExists = true;
        }

        public async Task ClearStateAsync(GrainId grainId, IGrainState<FeatureFlagState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();

            await dbContext.FeatureFlags
                .Where(x => x.Id == GetEntityId(grainId))
                .ExecuteDeleteAsync(cancellationToken);

            grainState.RecordExists = false;
        }
    }
}
