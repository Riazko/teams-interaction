using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Tasks
{
    internal class DeleteTaskEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/tasks/{taskId}", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Удалить задачу")
                .WithTags("tasks")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] TaskId taskId,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdAsync(taskId, cancellationToken);

            if (task is null)
            {
                return Results.NotFound();
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(task.IterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            if (!projectInstance.HasPermissionToDeleteTask(user, task))
            {
                return Results.Forbid();
            }

            await taskRepository.DeleteAsync(task, cancellationToken);

            return Results.NoContent();
        }
    }
}
