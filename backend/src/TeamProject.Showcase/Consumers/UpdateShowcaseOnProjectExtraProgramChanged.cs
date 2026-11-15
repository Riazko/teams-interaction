using Microsoft.EntityFrameworkCore;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;
using TeamProject.Showcase.Data;

namespace TeamProject.Showcase.Consumers
{
    /// <summary>
    /// Обновить данные витрин при изменении ОП ДПП проекта
    /// </summary>
    internal class UpdateShowcaseOnProjectExtraProgramChanged(ShowcaseDbContext dbContext) : IEventHandler<ProjectExtraProgramChanged>
    {
        public async Task HandleAsync(ProjectExtraProgramChanged message, CancellationToken cancellationToken)
        {
            var extraProgram = message.ExtraProgram;

            var entities = await dbContext.Showcase
                .Where(x => x.ProjectId == message.ProjectId)
                .ToListAsync(cancellationToken);

            foreach (var entity in entities)
            {
                if (extraProgram is not null)
                {
                    entity.SetExtraProgram(extraProgram.Id, extraProgram.Code, extraProgram.Name);
                }
                else
                {
                    entity.RemoveExtraProgram();
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
