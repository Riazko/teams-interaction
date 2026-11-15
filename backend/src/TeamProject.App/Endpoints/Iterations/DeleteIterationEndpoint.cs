using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Iterations
{
    public class DeleteIterationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/iterations/{iterationId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations");
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            TeamProjectDbContext dbContext,
            ITaskRepository taskRepository,
            IUserActionLog userActionLog,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken) ?? throw new EntityDoesNotExistException("Project instance does not exist");

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            var hasTasks = (await taskRepository.GetByIterationIdAsync(iterationId, cancellationToken)).Any();
            var hasGrades = await dbContext.HasGradesInTheIteration(iterationId, cancellationToken);

            var availability = projectInstance.CanDeleteIteration(user, iteration, hasTasks, hasGrades);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            projectInstance.RemoveIteration(user.Guid, iterationId);

            await dbContext.SaveChangesAsync(cancellationToken);

            await userActionLog.AddAsync(user, projectInstance.Id, $"The iteration {iterationId} was deleted by the user {user.Guid}", cancellationToken);

            return Results.NoContent();
        }
    }
}
