using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services.TaskServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Tasks
{
    public class MoveTaskEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPatch("/api/v2/tasks/{taskId}", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Изменить задачу")
                .WithTags("tasks")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class MoveTaskDTO
        {
            public int? IterationId { get; set; }
            public int? TaskState { get; set; }
            public int? Position { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] TaskId taskId,
            [FromBody] MoveTaskDTO dto,
            [FromServices] MoveTaskService service,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var newIterationId = dto.IterationId.HasValue ? new IterationId(dto.IterationId.Value) : null;
            var newTaskState = dto.TaskState.HasValue ? TaskState.Parse(dto.TaskState.Value) : null;

            var result = await service.MoveTaskAsync(user, taskId, newIterationId, newTaskState, dto.Position!.Value, cancellationToken);

            return result ? Results.NoContent() : Results.UnprocessableEntity(new FailureDTO(result.Errors));
        }
    }
}
