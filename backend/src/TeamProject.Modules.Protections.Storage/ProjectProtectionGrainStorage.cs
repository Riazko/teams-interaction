using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Modules.Protections.Storage.Data;
using TeamProject.Modules.Protections.Storage.Data.Entities;

namespace TeamProject.Modules.Protections.Storage
{
    internal class ProjectProtectionGrainStorage(IServiceProvider serviceProvider) : IGrainStorage
    {
        public async Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            if (grainState is IGrainState<ProjectProtectionState> protectionState)
            {
                using var scope = serviceProvider.CreateScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<ProjectProtectionDbContext>();

                var entity = await dbContext.Protections
                    .AsNoTracking()
                    .SingleOrDefaultAsync(x => x.InstanceId == GetEntityId(grainId));

                if (entity is not null)
                {
                    protectionState.State = new ProjectProtectionState()
                    {
                        CreatorId = entity.CreatorId,
                        CreatedAt = entity.CreatedAt,
                        Date = entity.Date,
                        BeginTime = entity.BeginTime,
                        EndTime = entity.EndTime,
                        Online = entity.Online,
                        Location = entity.Location,
                        Comment = entity.Comment,
                    };
                    protectionState.RecordExists = true;
                }
                else
                {
                    protectionState.RecordExists = false;
                }
                protectionState.ETag = string.Empty;
            }
            else
            {
                throw new InvalidOperationException($"Тип [{grainState.GetType().Name}] не поддерживается этим хранилищем состояния");
            }
        }

        public async Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            if (grainState is IGrainState<ProjectProtectionState> protectionState)
            {
                using var scope = serviceProvider.CreateScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<ProjectProtectionDbContext>();

                if (protectionState.RecordExists)
                {
                    await dbContext.Protections
                        .Where(x => x.InstanceId == GetEntityId(grainId))
                        .ExecuteUpdateAsync(x => x
                            .SetProperty(p => p.CreatorId, protectionState.State.CreatorId)
                            .SetProperty(p => p.CreatedAt, protectionState.State.CreatedAt)
                            .SetProperty(p => p.Date, protectionState.State.Date)
                            .SetProperty(p => p.BeginTime, protectionState.State.BeginTime)
                            .SetProperty(p => p.EndTime, protectionState.State.EndTime)
                            .SetProperty(p => p.Online, protectionState.State.Online)
                            .SetProperty(p => p.Location, protectionState.State.Location)
                            .SetProperty(p => p.Comment, protectionState.State.Comment));
                }
                else
                {
                    dbContext.Protections.Add(new ProtectionEntity()
                    {
                        InstanceId = GetEntityId(grainId),
                        CreatorId = protectionState.State.CreatorId,
                        CreatedAt = DateTime.UtcNow,
                        Date = protectionState.State.Date,
                        BeginTime = protectionState.State.BeginTime,
                        EndTime = protectionState.State.EndTime,
                        Online = protectionState.State.Online,
                        Location = protectionState.State.Location,
                        Comment = protectionState.State.Comment,
                    });
                    await dbContext.SaveChangesAsync();
                }

                protectionState.RecordExists = true;
                protectionState.ETag = string.Empty;
            }
            else
            {
                throw new InvalidOperationException($"Тип [{grainState.GetType().Name}] не поддерживается этим хранилищем состояния");
            }
        }

        public async Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            if (grainState is IGrainState<ProjectProtectionState> protectionState)
            {
                using var scope = serviceProvider.CreateScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<ProjectProtectionDbContext>();

                await dbContext.Protections
                    .Where(x => x.InstanceId == GetEntityId(grainId))
                    .ExecuteDeleteAsync();

                protectionState.RecordExists = false;
                protectionState.ETag = string.Empty;
            }
            else
            {
                throw new InvalidOperationException($"Тип [{grainState.GetType().Name}] не поддерживается этим хранилищем состояния");
            }
        }

        private static InstanceId GetEntityId(GrainId grainId)
        {
            if (!grainId.TryGetGuidKey(out var userId, out _))
            {
                throw new ArgumentException("Идентификатор должен быть типа GUID");
            }
            return new(userId);
        }
    }
}
