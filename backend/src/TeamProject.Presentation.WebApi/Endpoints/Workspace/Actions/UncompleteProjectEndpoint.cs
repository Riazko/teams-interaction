using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Actions
{
    internal class UncompleteProjectEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPatch("/api/v2/workspaces/{id}/reopen-exam-sheet", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Открыть закрытый экзаменационный лист")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.IsAdmin)
            {
                return Results.Forbid();
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            projectInstance.ReOpenExamSheet(user.Guid);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
