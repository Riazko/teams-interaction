using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Iterations
{
    internal class GetIterationsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/iterations", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить итерации проекта")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetIterationsResponseItem>));
        }

        private record GetIterationsResponseItem(IterationId Id, string Title, string? Description, DateRange LivePeriod);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var dto = projectInstance.Iterations.Select(iteration => new GetIterationsResponseItem(iteration.Id, iteration.Title, iteration.Description, iteration.LivePeriod));

            return Results.Ok(dto);
        }
    }
}
