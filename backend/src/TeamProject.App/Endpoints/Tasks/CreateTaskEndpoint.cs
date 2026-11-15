using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Tasks
{
    public class CreateTaskEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations/{iterationId}/tasks", HandleAsync)
                .RequireAuthorization()
                .Produces(StatusCodes.Status204NoContent);
        }

        public class CreateTaskDTO
        {
            public string? Title { get; set; } = null!;
            public string? Description { get; set; }
            public DateOnly? Deadline { get; set; }
            public StudentId? StudentId { get; set; } = null!;
            public int? State { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] CreateTaskDTO dto,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            IUserActionLog userActionLog,
            IEventBus eventBus,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return Results.BadRequest(new FailureDTO("Поле \"Название\" обязательное для заполнения"));
            }

            if (dto.Deadline is null)
            {
                return Results.BadRequest(new FailureDTO("Поле \"Срок выполнения\" обязательное для заполнения"));
            }

            if (dto.StudentId is null)
            {
                return Results.BadRequest(new FailureDTO("Поле \"Исполнитель\" обязательное для заполнения"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            var availability = projectInstance.CanCreateTask(user, iteration);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            var state = dto.State.HasValue ? TaskState.Parse(dto.State.Value) : null;

            if (state == TaskState.COMPLETED && projectInstance.IsUserAParticipant(user.Guid))
            {
                return Results.UnprocessableEntity(new FailureDTO("Студенты не могут создавать задачи в колонке \"Сделано\""));
            }

            var participant = projectInstance
                .GetParticipants()
                .SingleOrDefault(x => x.StudentId == dto.StudentId);

            if (participant is null)
            {
                return Results.NotFound();
            }

            var tasksInTheIteration = await taskRepository.GetByIterationIdAsync(iterationId, cancellationToken);

            var position = tasksInTheIteration.Any() ? tasksInTheIteration.Max(x => x.Position) + 1 : 0;

            if (dto.Deadline < iteration.Beginning)
            {
                return Results.UnprocessableEntity(new FailureDTO("Срок выполнения не может быть ранее даты начала итерации"));
            }

            if (iteration.Ending < dto.Deadline)
            {
                return Results.UnprocessableEntity(new FailureDTO("Срок выполнения не может быть позднее даты завершения итерации"));
            }

            if (dto.Deadline < DateOnly.FromDateTime(DateTime.Now))
            {
                return Results.UnprocessableEntity(new FailureDTO("Срок выполнения не может быть ранее текущей даты"));
            }

            var task = new TaskEntity(user.Guid, iterationId, dto.Title, dto.Description, participant.Id, dto.Deadline.Value, state);

            await taskRepository.CreateAsync(task, cancellationToken);

            await userActionLog.AddAsync(user, projectInstance.Id, $"The task {task.Id} was created by the user [{user.Guid}]", cancellationToken);
            await userActionLog.AddAsync(user, projectInstance.Id, $"The task {task.Id} was assigned to the participant {participant.Id} by the user [{user.Guid}]", cancellationToken);

            await eventBus.PublishAsync(new TaskAssignedToStudentEvent(task.Id, participant.Id), cancellationToken);

            return Results.NoContent();
        }
    }
}
