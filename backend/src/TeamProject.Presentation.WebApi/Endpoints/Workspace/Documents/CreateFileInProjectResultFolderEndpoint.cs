using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.Validators;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateFileInProjectResultFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/documents/results/files", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Создать файл в папке итогов проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] CreateFileDTO requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                return Results.BadRequest(new FailureDTO("Не указано название документа"));
            }

            if (requestDTO.File is null || requestDTO.File.Name is null || requestDTO.File.Base64 is null)
            {
                return Results.BadRequest(new FailureDTO("Отсутствует файл"));
            }

            var uploadedExt = Path.GetExtension(requestDTO.File.Name);

            if (FileValidator.VIDEO_FILE_EXTENSIONS.Contains(uploadedExt.TrimStart('.'), StringComparer.OrdinalIgnoreCase))
            {
                return Results.BadRequest(new FailureDTO($"Формат файла {uploadedExt} не разрешен"));
            }

            if (!UploadedFile.TryCreateFromBase64String(requestDTO.File.Name, requestDTO.File.Base64, out var uploadedFile))
            {
                return Results.BadRequest(new FailureDTO("Не удалось десериализовать тело файла"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateFileInTheProjectResultFolder(user, uploadedFile, requestDTO.Title, requestDTO.Description);

            if (result)
            {
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.NoContent();
            }
            else
            {
                return Results.UnprocessableEntity(new FailureDTO(result.Errors));
            }
        }
    }
}
