using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.UsersModuleEvents
{
    public class UpdateCatalogOnPersonFullNameChanged(
        IUsersModule usersModule,
        TeamProjectDbContext dbContext,
        IEventBus eventBus) : IEventHandler<PersonFullNameChanged>
    {
        public async Task HandleAsync(PersonFullNameChanged message, CancellationToken cancellationToken = default)
        {
            var person = await usersModule.GetPersonByGuidAsync(message.UserGuid, cancellationToken);

            if (person is not null)
            {
                var instanceIds = await GetProjectInstanceIdsAsync(person.Guid, cancellationToken);

                var events = instanceIds.Select(x => new WorkspaceIndexUpdateRequested(x));

                var tasks = events.Select(x => eventBus.PublishAsync(x, cancellationToken));

                await Task.WhenAll(tasks);
            }
        }

        private async Task<IEnumerable<InstanceId>> GetProjectInstanceIdsAsync(UserGuid userGuid, CancellationToken cancellationToken)
        {
            var ids1 = await dbContext.Participants
                .AsNoTracking()
                .Where(x => x.UserGuid == userGuid)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.InstanceId)
                .ToListAsync(cancellationToken);

            var ids2 = await dbContext.Subgroups
                .AsNoTracking()
                .Where(x => x.CuratorId == userGuid)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.InstanceId)
                .ToListAsync(cancellationToken);

            var ids3 = await dbContext.ProjectInstances
                .AsNoTracking()
                .Join(dbContext.Projects, x => x.ProjectId, x => x.Id, (x, y) => new
                {
                    x.Id,
                    y.ExternalCuratorId,
                })
                .Where(x => x.ExternalCuratorId == userGuid)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            return ids1.Union(ids2).Union(ids3).Distinct();
        }
    }
}
