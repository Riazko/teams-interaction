using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Protections.Contract;
using TeamProject.Modules.Protections.Contract.Models;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared.EventBus;

namespace TeamProject.Modules.Protections
{
    internal class ProjectProtectionGrain(
        [PersistentState(nameof(ProjectProtectionState), nameof(ProjectProtectionState))] IPersistentState<ProjectProtectionState> ps,
        IEventBus eventBus,
        IUsersModule usersModule) : Grain, IProjectProtectionGrain
    {
        public Task<bool> ExistsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(ps.RecordExists);
        }

        public Task<ProjectProtection> GetDetailsAsync(CancellationToken cancellationToken = default)
        {
            if (ps.RecordExists)
            {
                return Task.FromResult(new ProjectProtection()
                {
                    CreatorId = ps.State.CreatorId,
                    CreatedAt = ps.State.CreatedAt,
                    Date = ps.State.Date,
                    TimeRange = new TimeRange(ps.State.BeginTime, ps.State.EndTime),
                    Online = ps.State.Online,
                    Location = ps.State.Location,
                    Comment = ps.State.Comment,
                });
            }
            else
            {
                throw new InvalidOperationException("Защита проекта еще не назначена");
            }
        }

        public async Task CreateAsync(
            UserGuid creatorId,
            DateOnly date,
            TimeRange timeRange,
            bool online,
            string location,
            string? comment,
            CancellationToken cancellationToken = default)
        {
            if (ps.RecordExists)
            {
                throw new InvalidOperationException("Защита проекта уже назначена");
            }
            else
            {
                ps.State.CreatorId = creatorId;
                ps.State.CreatedAt = DateTime.UtcNow;
                ps.State.Date = date;
                ps.State.BeginTime = timeRange.Beginning;
                ps.State.EndTime = timeRange.Ending;
                ps.State.Online = online;
                ps.State.Location = location;
                ps.State.Comment = comment;

                await ps.WriteStateAsync(cancellationToken);

                var protectionCreated = new ProtectionCreated(GetProjectInstanceId(), ps.State.CreatorId, ps.State.Date, new TimeRange(ps.State.BeginTime, ps.State.EndTime), ps.State.Online, ps.State.Location, ps.State.Comment);

                await eventBus.PublishAsync(protectionCreated, cancellationToken);
            }
        }

        public async Task UpdateAsync(
            DateOnly date,
            TimeRange timeRange,
            bool online,
            string location,
            string? comment,
            CancellationToken cancellationToken = default)
        {
            if (ps.RecordExists)
            {
                ps.State.Date = date;
                ps.State.BeginTime = timeRange.Beginning;
                ps.State.EndTime = timeRange.Ending;
                ps.State.Online = online;
                ps.State.Location = location;
                ps.State.Comment = comment;

                await ps.WriteStateAsync(cancellationToken);

                var protectionChanged = new ProtectionChanged(GetProjectInstanceId(), ps.State.CreatorId, ps.State.Date, new TimeRange(ps.State.BeginTime, ps.State.EndTime), ps.State.Online, ps.State.Location, ps.State.Comment);

                await eventBus.PublishAsync(protectionChanged, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Защита проекта еще не назначена");
            }
        }

        public async Task<IPersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default)
        {
            if (ps.RecordExists)
            {
                var user = await usersModule.GetPersonByGuidAsync(ps.State.CreatorId, cancellationToken) ?? throw new InvalidOperationException("User not found");
                return user;
            }
            else throw new InvalidOperationException("Защита проекта еще не назначена");
        }

        /// <summary>
        /// Получить идентификатор экземпляра проекта
        /// </summary>
        protected InstanceId GetProjectInstanceId() => new(this.GetPrimaryKey());
    }
}
