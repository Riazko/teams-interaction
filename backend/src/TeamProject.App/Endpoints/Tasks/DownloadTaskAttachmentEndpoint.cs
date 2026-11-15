using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Tasks
{
    internal class DownloadTaskAttachmentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/task-attachments/{attachmentId}/download", HandleAsync)
                .RequireAuthorization()
                .WithTags("tasks");
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] int attachmentId,
            ICoreDbContext dbContext,
            IConfiguration configuration,
            ITaskRepository taskRepository,
            ITaskAttachmentRepository taskAttachmentRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            string rootPath = configuration["STORAGE_PATH"] ?? throw new NullReferenceException(ErrorMessage.STORAGE_PATH_NOT_SET);

            var taskAttachment = await taskAttachmentRepository.GetByIdAsync(attachmentId, cancellationToken);

            if (taskAttachment is null)
            {
                return Results.NotFound();
            }

            var task = await taskRepository.GetByIdAsync(taskAttachment.TaskId, cancellationToken);

            if (task is null)
            {
                return Results.NotFound();
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(task.IterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var filepath = Path.Combine(rootPath, "documents", "attachs", taskAttachment.Id.ToString());

            if (!File.Exists(filepath))
            {
                return Results.NotFound();
            }

            var fileContent = await File.ReadAllBytesAsync(filepath, cancellationToken);

            return Results.File(fileContent, "application/octet-stream", taskAttachment.Filename);
        }
    }
}
