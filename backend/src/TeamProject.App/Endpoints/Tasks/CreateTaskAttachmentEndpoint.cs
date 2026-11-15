using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Incoming;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Tasks
{
    public class CreateTaskAttachmentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/tasks/{taskId}/attachments", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Изменить задачу")
                .WithTags("tasks")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class CreateTaskAttachmentDTO
        {
            public Base64SerializedFileDTO File { get; set; } = null!;
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] TaskId taskId,
            [FromBody] CreateTaskAttachmentDTO dto,
            IConfiguration configuration,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
            ITaskAttachmentRepository taskAttachmentRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            string rootPath = configuration["STORAGE_PATH"] ?? throw new InvalidConfigurationException(ErrorMessage.STORAGE_PATH_NOT_SET);

            if (string.IsNullOrEmpty(dto.File.Name) || string.IsNullOrEmpty(dto.File.Base64) || !UploadedFile.TryCreateFromBase64String(dto.File.Name, dto.File.Base64, out var uploadedFile))
            {
                return Results.BadRequest(new FailureDTO("Файл отсутствует"));
            }

            var task = await taskRepository.GetByIdAsync(taskId, cancellationToken);

            if (task is null)
            {
                return Results.NotFound(new FailureDTO("Задача не найдена"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(task.IterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound(new FailureDTO("Экземпляр проекта не найден"));
            }

            var canCreate = user.IsAdmin || projectInstance.IsUserACurator(user.Guid) || projectInstance.IsUserAParticipant(user.Guid);

            if (!canCreate)
            {
                return Results.UnprocessableEntity(new FailureDTO("Вы не можете выполнять это действие"));
            }

            var taskAttachment = new TaskAttachmentEntity(taskId, user.Guid, uploadedFile.Name);

            await taskAttachmentRepository.CreateAsync(taskAttachment, cancellationToken);

            try
            {
                var filepath = Path.Combine(rootPath, "documents", "attachs", taskAttachment.Id.ToString());

                if (File.Exists(filepath))
                {
                    throw new Exception("File already exists");
                }

                await File.WriteAllBytesAsync(filepath, uploadedFile.Content, cancellationToken);
            }
            catch
            {
                await taskAttachmentRepository.DeleteAsync(taskAttachment, cancellationToken);

                return Results.UnprocessableEntity(ErrorMessage.FAILED_TO_SAVE_FILE);
            }

            return Results.NoContent();
        }
    }
}
