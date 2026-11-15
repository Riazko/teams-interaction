using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Data;
using TeamProject.Modules.Users.Data.Entities;
using TeamProject.Modules.Users.Grains.SystemUser;

namespace TeamProject.Modules.Users.Storage.StateStorages
{
    internal class SystemUserStateStorage(IServiceProvider serviceProvider) : ITypedGrainStateStorage<SystemUserState>
    {
        private static string GetEntityId(GrainId grainId) => grainId.ToString();

        public async Task ReadStateAsync(GrainId grainId, IGrainState<SystemUserState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var entity = await dbContext.SystemUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Username == GetEntityId(grainId), cancellationToken: cancellationToken);

            grainState.State = new SystemUserState();

            if (entity is not null)
            {
                grainState.State.PasswordHash = entity.PasswordHash;
                grainState.ETag = entity.Version.ToString();
                grainState.RecordExists = true;
            }
            else
            {
                grainState.RecordExists = false;
                grainState.ETag = EntityVersion.Initial.ToString();
            }
        }

        public async Task WriteStateAsync(GrainId grainId, IGrainState<SystemUserState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var grainStateData = grainState.State;

            if (grainState.RecordExists)
            {
                var version = EntityVersion.FromETag(grainState.ETag);

                var rowsAffected = await dbContext.SystemUsers
                    .Where(x => x.Username == GetEntityId(grainId))
                    .Where(x => x.Version == version)
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.PasswordHash, grainStateData.PasswordHash)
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
                dbContext.SystemUsers.Add(new SystemUserEntity(GetEntityId(grainId), grainState.State.PasswordHash));

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            grainState.RecordExists = true;
        }

        public async Task ClearStateAsync(GrainId grainId, IGrainState<SystemUserState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            await dbContext.SystemUsers
                .Where(x => x.Username == GetEntityId(grainId))
                .ExecuteDeleteAsync(cancellationToken);

            grainState.RecordExists = false;
            grainState.ETag = string.Empty;
        }
    }
}
