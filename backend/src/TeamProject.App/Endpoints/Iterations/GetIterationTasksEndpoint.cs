using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Iterations
{
    internal class GetIterationTasksEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            // используется для выбора исполнителя задачи
            builder
                .MapGet("/api/v2/iterations/{iterationId}/tasks", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Получить задачи итерации")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<IterationFeedbackEntity>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            IAuthenticatedUser user,
            TeamProjectDbContext dbContext,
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

            var tasks = await dbContext.Tasks
                .AsNoTracking()
                .Where(x => x.IterationId == iterationId)
                .Where(x => !EF.Property<bool>(x, HiddenEntityField.IS_DELETED))
                .ToListAsync(cancellationToken);

            var tasksWithExecutor = await Task.WhenAll(tasks.Select(async task =>
            {
                try
                {
                    if (task.ExecutorParticipantId is not null)
                    {
                        var participant = projectInstance.GetParticipantById(task.ExecutorParticipantId);

                        if (participant is not null)
                        {
                            var person = await participant.GetPersonAsync(cancellationToken);

                            return new TaskWithExecutor(task, participant, person);
                        }
                    }
                }
                catch
                {
                    // ignore
                }
                return new TaskWithExecutor(task, null, null);
            }));

            var attachmentNumbers = await dbContext.TaskAttachments
                .AsNoTracking()
                .Join(dbContext.Tasks, a => a.TaskId, t => t.Id, (a, t) => new
                {
                    Task = t,
                    Attachment = a,
                })
                .Where(x => x.Task.IterationId == iterationId)
                .GroupBy(x => x.Task.Id, (x, y) => new
                {
                    TaskId = x,
                    Amount = y.Count()
                })
                .ToDictionaryAsync(x => x.TaskId, x => x.Amount, cancellationToken);

            var commentNumbers = await dbContext.TaskComments
                .AsNoTracking()
                .Join(dbContext.Tasks, a => a.TaskId, t => t.Id, (a, t) => new
                {
                    Task = t,
                    Attachment = a,
                })
                .Where(x => x.Task.IterationId == iterationId)
                .GroupBy(x => x.Task.Id, (x, y) => new
                {
                    TaskId = x,
                    Amount = y.Count()
                })
                .ToDictionaryAsync(x => x.TaskId, x => x.Amount, cancellationToken);

            var planned = GetTasksByStatus(tasksWithExecutor, null, attachmentNumbers, commentNumbers);
            var inProgress = GetTasksByStatus(tasksWithExecutor, TaskState.IN_PROGRESS, attachmentNumbers, commentNumbers);
            var onChecking = GetTasksByStatus(tasksWithExecutor, TaskState.ON_CHECKING, attachmentNumbers, commentNumbers);
            var completed = GetTasksByStatus(tasksWithExecutor, TaskState.COMPLETED, attachmentNumbers, commentNumbers);

            return Results.Ok(new TasksDTO(planned, inProgress, onChecking, completed));
        }

        private static IEnumerable<TasksTaskDTO> GetTasksByStatus(IEnumerable<TaskWithExecutor> tasks, TaskState? taskState, Dictionary<TaskId, int> attachmentNumbers, Dictionary<TaskId, int> commentNumbers)
        {
            var items = tasks
                .Where(x => x.Task.Status == taskState)
                .OrderBy(x => x.Task.Position)
                .Select(task =>
                {
                    var executor = task.Participant is not null && task.Executor is not null
                        ? new TaskExecutorDTO(task.Participant.UserGuid, task.Participant.StudentId, task.Executor.FullName, task.Executor.AvatarUrl)
                        : null;

                    return new TasksTaskDTO(task.Task.Id, task.Task.Title, task.Task.Deadline, executor)
                    {
                        NumberOfAttachments = attachmentNumbers.TryGetValue(task.Task.Id, out int numberOfAttachments) ? numberOfAttachments : 0,
                        NumberOfComments = commentNumbers.TryGetValue(task.Task.Id, out int numberOfComments) ? numberOfComments : 0,
                    };
                });

            return items;
        }

        private record TasksDTO(IEnumerable<TasksTaskDTO> Planned, IEnumerable<TasksTaskDTO> InProgress, IEnumerable<TasksTaskDTO> OnChecking, IEnumerable<TasksTaskDTO> Completed);

        private record TasksTaskDTO(TaskId Id, string Title, DateOnly? Deadline, TaskExecutorDTO? Executor)
        {
            public int NumberOfAttachments { get; init; }
            public int NumberOfComments { get; init; }
        }

        public record TaskExecutorDTO(UserGuid Id, StudentId StudentId, string Fullname, Uri? Photo);

        private record TaskWithExecutor(TaskEntity Task, Participant? Participant, IPersonDetails? Executor);
    }
}
