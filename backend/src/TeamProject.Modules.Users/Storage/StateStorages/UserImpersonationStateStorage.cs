using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using System.Text;
using System.Text.Json;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Data;
using TeamProject.Modules.Users.Data.Entities;
using TeamProject.Modules.Users.Grains.UserImpersonation;

namespace TeamProject.Modules.Users.Storage.StateStorages
{
    internal class UserImpersonationStateStorage(IServiceProvider serviceProvider) : ITypedGrainStateStorage<UserImpersonationState>
    {
        public async Task ReadStateAsync(GrainId grainId, IGrainState<UserImpersonationState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var entity = await dbContext.UserImpersonations
                .AsNoTracking()
                .OrderByDescending(x => x.Version) // чтобы не ругался EF
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            grainState.State = new UserImpersonationState();

            if (entity is not null)
            {
                grainState.State.Impersonations = DeserializeImpersonations(entity.Payload);

                grainState.ETag = entity.Version.ToString();
                grainState.RecordExists = true;
            }
            else
            {
                grainState.ETag = EntityVersion.Initial.ToString();
                grainState.RecordExists = false;
            }
        }

        public async Task WriteStateAsync(GrainId grainId, IGrainState<UserImpersonationState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

            var payload = SerializeImpersonations(grainState.State.Impersonations);

            if (grainState.RecordExists)
            {
                var version = EntityVersion.FromETag(grainState.ETag);

                var rowsAffected = await dbContext.UserImpersonations
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.Payload, payload)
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
                await dbContext.Set<UserImpersonationEntity>()
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.Payload, payload)
                        .SetProperty(p => p.CreatedAt, DateTime.UtcNow)
                        .SetProperty(p => p.UpdatedAt, (DateTime?)null)
                        .SetProperty(p => p.Version, EntityVersion.Initial),
                        cancellationToken);
            }

            grainState.RecordExists = true;
        }

        public Task ClearStateAsync(GrainId grainId, IGrainState<UserImpersonationState> grainState, CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("Удалять хранилище настроек имперсонации запрещено");
        }

        #region Сериализация и десериализация

        private static Dictionary<Guid, Guid> DeserializeImpersonations(string? payload)
        {
            var impersonations = new Dictionary<Guid, Guid>();

            if (string.IsNullOrWhiteSpace(payload))
            {
                return impersonations;
            }

            using JsonDocument document = JsonDocument.Parse(payload);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return impersonations;
            }

            foreach (var jsonElementImpersonation in document.RootElement.EnumerateObject())
            {
                if (Guid.TryParse(jsonElementImpersonation.Name, out var userGuid))
                {
                    if (jsonElementImpersonation.Value.ValueKind == JsonValueKind.String)
                    {
                        if (Guid.TryParse(jsonElementImpersonation.Value.GetString(), out var impersonatedUserId))
                        {
                            impersonations.Add(userGuid, impersonatedUserId);
                        }
                    }
                }
            }

            return impersonations;
        }

        private static string? SerializeImpersonations(Dictionary<Guid, Guid> impersonations)
        {
            if (impersonations.Count == 0)
            {
                return null;
            }

            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();

            foreach (var impersonation in impersonations)
            {
                writer.WriteString(impersonation.Key.ToString(), impersonation.Value.ToString());
            }

            writer.WriteEndObject();
            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        #endregion
    }
}
