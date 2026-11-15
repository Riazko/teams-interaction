using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Data;
using TeamProject.Modules.Users.Data.Entities;
using TeamProject.Modules.Users.Grains.Person;

namespace TeamProject.Modules.Users.Storage.StateStorages
{
    internal class PersonStateStorage(IServiceProvider serviceProvider) : ITypedGrainStateStorage<PersonState>
    {
        private static UserGuid GetEntityId(GrainId grainId)
        {
            if (!grainId.TryGetGuidKey(out var userId, out _))
            {
                throw new ArgumentException("Идентификатор пользователя должен быть гуидом");
            }
            return new(userId);
        }

        public async Task ReadStateAsync(GrainId grainId, IGrainState<PersonState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var entity = await dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserGuid == GetEntityId(grainId), cancellationToken: cancellationToken);

            grainState.State = new PersonState();

            if (entity is not null)
            {
                grainState.State.Id = entity.Id;
                grainState.State.FullName = entity.FullName;
                grainState.State.Account = entity.Account;
                grainState.State.PhoneNumber = entity.PhoneNumber;
                grainState.State.EmailAddress = entity.EmailAddress;
                grainState.State.AvatarFileName = entity.AvatarFileName;
                grainState.State.TeacherKey = entity.TeacherKey;
                grainState.State.GitLabId = entity.GitLabId;
                grainState.State.ExternalEmailAddress = entity.ExternalEmailAddress;
                grainState.State.IsExternal = entity.IsExternal;
                grainState.State.Permissions = entity.Permissions;
                grainState.State.AdvertClosedAt = entity.AdvertClosedAt;
                grainState.State.BotModalClosedAt = entity.BotModalClosedAt;
                grainState.State.UpdatedAt = entity.UpdatedAt;

                grainState.ETag = entity.Version.ToString();
                grainState.RecordExists = true;
            }
            else
            {
                grainState.ETag = EntityVersion.Initial.ToString();
                grainState.RecordExists = false;
            }
        }

        public async Task WriteStateAsync(GrainId grainId, IGrainState<PersonState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var grainStateData = grainState.State;

            if (grainState.RecordExists)
            {
                var version = EntityVersion.FromETag(grainState.ETag);

                var rowsAffected = await dbContext.Users
                    .Where(x => x.UserGuid == GetEntityId(grainId))
                    .Where(x => x.Version == version)
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.Account, grainStateData.Account)
                        .SetProperty(p => p.FullName, grainStateData.FullName)
                        .SetProperty(p => p.EmailAddress, grainStateData.EmailAddress)
                        .SetProperty(p => p.PhoneNumber, grainStateData.PhoneNumber)
                        .SetProperty(p => p.ExternalEmailAddress, grainStateData.ExternalEmailAddress)
                        .SetProperty(p => p.AvatarFileName, grainStateData.AvatarFileName)
                        .SetProperty(p => p.GitLabId, grainStateData.GitLabId)
                        .SetProperty(p => p.TeacherKey, grainStateData.TeacherKey)
                        .SetProperty(p => p.IsExternal, grainStateData.IsExternal)
                        .SetProperty(p => p.Permissions, grainStateData.Permissions)
                        .SetProperty(p => p.AdvertClosedAt, grainStateData.AdvertClosedAt)
                        .SetProperty(p => p.BotModalClosedAt, grainStateData.BotModalClosedAt)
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
                var entity = new UserEntity(GetEntityId(grainId), grainState.State.Account, grainState.State.FullName)
                {
                    EmailAddress = grainStateData.EmailAddress,
                    PhoneNumber = grainStateData.PhoneNumber,
                    ExternalEmailAddress = grainStateData.ExternalEmailAddress,
                    AvatarFileName = grainStateData.AvatarFileName,
                    GitLabId = grainStateData.GitLabId,
                    TeacherKey = grainStateData.TeacherKey,
                    IsExternal = grainStateData.IsExternal,
                    Permissions = grainStateData.Permissions,
                    AdvertClosedAt = grainStateData.AdvertClosedAt,
                    BotModalClosedAt = grainStateData.BotModalClosedAt,
                };

                dbContext.Users.Add(entity);

                var rowsAffected = await dbContext.SaveChangesAsync(cancellationToken);

                grainStateData.Id = entity.Id;
            }

            grainState.RecordExists = true;
        }

        public Task ClearStateAsync(GrainId grainId, IGrainState<PersonState> grainState, CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("Удалять пользователей запрещено");
        }
    }
}
