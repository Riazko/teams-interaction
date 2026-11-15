using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Site.IndustryExperts
{
    internal class DeleteIndustryExpertEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/workspaces/{instanceId}/project-result/industry-experts/{expertId}", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Удалить отраслевого эксперта для сайта-визитки проекта")
                .WithTags("site")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] Guid expertId,
            TeamProjectDbContext dbContext,
            IEventBus eventBus,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToDeleteIndustryExpert(user))
            {
                return Results.Forbid();
            }

            var industryExpert = await dbContext.ProjectInstanceResultExperts
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.Id == expertId)
                .SingleOrDefaultAsync(cancellationToken);

            if (industryExpert is null)
            {
                return Results.NotFound();
            }

            dbContext.ProjectInstanceResultExperts.Remove(industryExpert);

            await dbContext.SaveChangesAsync(cancellationToken);
            await eventBus.PublishAsync(new ProjectInstanceResultChanged(projectInstance.Id.Value), cancellationToken);

            return Results.NoContent();
        }
    }
}
