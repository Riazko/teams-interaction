using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Integrations.LKP.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Actions
{
    internal class InviteExpertsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/experts", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Отправить приглашение экспертам")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] IEnumerable<Guid> expertIds,
            ICoreDbContext dbContext,
            IPartnerService partnerService,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToInviteExperts(user))
            {
                return Results.Forbid();
            }

            foreach (var userId in expertIds)
            {
                projectInstance.InviteExpert(userId);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
