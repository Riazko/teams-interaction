using Microsoft.AspNetCore.Mvc;
using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Tasks
{
    internal class GetTaskEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/tasks/{taskId}", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Получить данные для заданной задачи")
                .WithTags("tasks")
                .Produces(StatusCodes.Status200OK, typeof(GetTaskResponse));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] TaskId taskId,
            IAuthenticatedUser user,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            ITaskAttachmentRepository taskAttachmentRepository,
            ITaskCommentRepository taskCommentRepository,
            ITaskStateChangeRepository taskStateChangeRepository,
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

            var iteration = projectInstance.Iterations.Single(x => x.Id == task.IterationId);

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            Participant? participant = null;

            try
            {
                if (task.ExecutorParticipantId is not null)
                {
                    participant = projectInstance.GetParticipantById(task.ExecutorParticipantId);
                }
            }
            catch { }

            var attachments = await taskAttachmentRepository.GetByTaskIdAsync(taskId, cancellationToken);

            var comments = await taskCommentRepository.GetByTaskIdAsync(taskId, cancellationToken);

            var stateChanges = await taskStateChangeRepository.GetByTaskIdAsync(taskId, cancellationToken);

            var attachmentTasks = attachments.Select(async x =>
            {
                var creator = await x.GetCreatorAsync(cancellationToken);

                return new TaskAttachmentDTO(x.Id, x.CreatedAt, GetPersonDTO(creator), x.Filename);
            });

            var commentTasks = comments.Select(async x =>
            {
                var creator = await x.GetCreatorAsync(cancellationToken);

                return new TaskCommentDTO(x.Id, x.CreatedAt, GetPersonDTO(creator), x.Message);
            });

            var stateChangeTasks = stateChanges.Select(async x =>
            {
                var creator = await x.GetCreatorAsync(cancellationToken);

                return new TaskStateChangeDTO(x.Id, x.CreatedAt, GetPersonDTO(creator), x.Source, x.Target);
            });

            var creator = await task.GetCreatorAsync(cancellationToken);

            var dto = new GetTaskResponse(new TaskDTO(task.Id, task.CreatedAt, GetPersonDTO(creator), task.Title, task.Description, task.Key, task.Deadline, participant?.StudentId))
            {
                Attachments = await Task.WhenAll(attachmentTasks),
                Comments = await Task.WhenAll(commentTasks),
                StateChanges = await Task.WhenAll(stateChangeTasks),
                Permissions = new TaskPermissionsDTO() // TODO: реализовать более сложную проверку "своей" тематической группы, а пока и так сойдет
                {
                    CanChange = !projectInstance.Completed && projectInstance.HasPermissionToChangeTask(user, task),
                    CanDelete = !projectInstance.Completed && projectInstance.HasPermissionToDeleteTask(user, task),
                },
            };

            return Results.Ok(dto);
        }

        #region DTO

        private class GetTaskResponse(TaskDTO taskDTO)
        {
            public TaskDTO Task { get; set; } = taskDTO;
            public IEnumerable<TaskAttachmentDTO> Attachments { get; set; } = null!;
            public IEnumerable<TaskCommentDTO> Comments { get; set; } = null!;
            public IEnumerable<TaskStateChangeDTO> StateChanges { get; set; } = null!;
            public TaskPermissionsDTO Permissions { get; set; } = null!;
        }

        private class TaskDTO(TaskId id, DateTime createdAt, PersonDTO creator, string title, string? description, bool isKey, DateOnly? deadline, StudentId? studentId)
        {
            protected TaskId id = id;
            public string Title { get; } = title;
            public string? Description { get; } = description;
            public DateOnly? Deadline { get; } = deadline;
            public bool IsKey { get; } = isKey;
            public StudentId? StudentId { get; } = studentId;
            public DateTime CreatedAt { get; } = createdAt;
            public PersonDTO Creator { get; } = creator;
        }

        private record TaskAttachmentDTO(int Id, DateTime CreatedAt, PersonDTO Person, string Filename);
        private record TaskCommentDTO(int Id, DateTime CreatedAt, PersonDTO Person, string Message);
        private record TaskStateChangeDTO(int Id, DateTime CreatedAt, PersonDTO Person, TaskState? FromState, TaskState? ToState);

        private class TaskPermissionsDTO
        {
            public bool CanChange { get; set; }
            public bool CanDelete { get; set; }
        }

        #endregion

        private static PersonDTO GetPersonDTO(IPersonDetails person)
        {
            return new PersonDTO(person.Guid, person.FullName, person.AvatarUrl?.ToString());
        }
    }
}
