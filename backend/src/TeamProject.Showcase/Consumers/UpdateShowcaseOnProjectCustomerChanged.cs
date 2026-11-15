using Microsoft.EntityFrameworkCore;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;
using TeamProject.Showcase.Data;

namespace TeamProject.Showcase.Consumers
{
    /// <summary>
    /// Обновить данные витрин при изменении организации заказчика проекта
    /// </summary>
    internal class UpdateShowcaseOnProjectCustomerChanged(ShowcaseDbContext dbContext) : IEventHandler<ProjectCustomerOrgChanged>
    {
        public async Task HandleAsync(ProjectCustomerOrgChanged message, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Showcase
                .Where(x => x.ProjectId == message.ProjectId)
                .ToListAsync(cancellationToken);

            foreach (var entity in entities)
            {
                entity.SetCustomerOrganizationName(message.OrganizationName);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
