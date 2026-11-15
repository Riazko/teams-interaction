using Microsoft.AspNetCore.Mvc;
using TeamProject.App.DTO.Outgoing.Shared;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Iterations
{
    internal class GetIterationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            // используется для выбора исполнителя задачи
            builder
                .MapGet("/api/v2/iterations/{iterationId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Получить итерацию")
                .Produces(StatusCodes.Status200OK, typeof(GetIterationResponse));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var iteration = projectInstance.GetIterationById(iterationId);

            var hasTasks = (await taskRepository.GetByIterationIdAsync(iterationId, cancellationToken)).Any();

            var hasGrades = await dbContext.HasGradesInTheIteration(iterationId, cancellationToken);

            var dto = new GetIterationResponse(iteration.Id, iteration.Title, iteration.Description, new DateRangeDTO(iteration.LivePeriod))
            {
                CanChange = projectInstance.CanChangeIteration(user, iteration),
                CanDelete = projectInstance.CanDeleteIteration(user, iteration, hasTasks, hasGrades),
                CanCreateTask = projectInstance.CanCreateTask(user, iteration),
            };

            return Results.Ok(dto);
        }

        private record GetIterationResponse(IterationId Id, string Title, string? Description, DateRangeDTO Dates)
        {
            public bool CanChange { get; init; }
            public bool CanDelete { get; init; }
            public bool CanCreateTask { get; init; }
        }
    }
}
