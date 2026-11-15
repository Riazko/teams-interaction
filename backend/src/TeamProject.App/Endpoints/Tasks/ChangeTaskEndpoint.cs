using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Tasks
{
    internal class ChangeTaskEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/tasks/{taskId}", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Изменить задачу")
                .WithTags("tasks")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class ChangeTaskRequest
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public DateOnly? Deadline { get; set; }
            public bool? IsKey { get; set; }
            public string? StudentId { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] TaskId taskId,
            [FromBody] ChangeTaskRequest requestDTO,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            IEventBus eventBus,
            IAuthenticatedUser user,
            IUserActionLog userActionLog,
            CancellationToken cancellationToken)
        {
            List<string> errors = [];

            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                errors.Add("Не заполнено название задачи");
            }

            if (!requestDTO.Deadline.HasValue)
            {
                errors.Add("Не указан срок выполнения");
            }

            if (string.IsNullOrEmpty(requestDTO.StudentId))
            {
                errors.Add("Не выбран исполнитель");
            }

            if (0 < errors.Count)
            {
                return Results.BadRequest(new FailureDTO(errors));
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

            var availability = projectInstance.IsItPossibleToChangeTask(task);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            if (!projectInstance.HasPermissionToChangeTask(user, task))
            {
                return Results.Forbid();
            }

            if (!StudentId.TryParse(requestDTO.StudentId!, out var studentId))
            {
                return Results.BadRequest(new FailureDTO("Некорректный формат идентификатора студента"));
            }

            var participant = projectInstance
                .GetParticipants()
                .SingleOrDefault(x => x.StudentId == studentId);

            if (participant is null)
            {
                return Results.BadRequest(new FailureDTO("Выбранный студент не является участником проекта"));
            }

            var executorChanged = task.ExecutorParticipantId != participant.Id;
            var deadline = task.Deadline!.Value;
            var iteration = projectInstance.GetIterationById(task.IterationId);

            if (task.Deadline != deadline)
            {
                if (deadline < iteration.Beginning)
                {
                    return Results.BadRequest(new FailureDTO("Срок выполнения не может быть ранее даты начала итерации"));
                }

                if (iteration.Ending < deadline)
                {
                    return Results.BadRequest(new FailureDTO("Срок выполнения не может быть позднее даты завершения итерации"));
                }

                if (deadline < DateOnly.FromDateTime(DateTime.Now))
                {
                    return Results.BadRequest(new FailureDTO("Срок выполнения не может быть ранее текущей даты"));
                }
            }

            task.Title = requestDTO.Title!;
            task.Description = requestDTO.Description;
            task.Key = requestDTO.IsKey ?? false;
            task.Deadline = deadline;
            task.ExecutorParticipantId = participant.Id;

            await taskRepository.UpdateAsync(task, cancellationToken);

            if (executorChanged) // TODO: перенести в сущность
            {
                await userActionLog.AddAsync(user, projectInstance.Id, $"The task {taskId} was assigned to the participant {participant.Id} by the user [{user.Guid}]", cancellationToken);

                await eventBus.PublishAsync(new TaskAssignedToStudentEvent(task.Id, participant.Id), cancellationToken);
            }

            return Results.NoContent();
        }
    }
}
