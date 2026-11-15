using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Tasks
{
    internal class CreateTaskCommentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/tasks/{taskId}/comments", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Добавить комментарий к задаче")
                .WithTags("tasks")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record CreateTaskCommentRequest(string? Message);

        private static async Task<IResult> HandleAsync(
            [FromRoute] TaskId taskId,
            [FromBody] CreateTaskCommentRequest requestDTO,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            ITaskCommentRepository taskCommentRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Message))
            {
                return Results.BadRequest(new FailureDTO("Не заполнен комментарий к задаче"));
            }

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

            if (!projectInstance.HasPermissionToCreateTaskComment(user))
            {
                return Results.Forbid();
            }

            var taskComment = new TaskCommentEntity(taskId, user.Guid, requestDTO.Message);

            await taskCommentRepository.CreateAsync(taskComment, cancellationToken);

            return Results.NoContent();
        }
    }
}
