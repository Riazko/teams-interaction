using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateFileInFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/documents/{folderId}/files", HandleAsync)
                .RequireAuthorization()
                .WithTags("documents")
                .WithSummary("Создать документ в папке")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] DocumentId folderId,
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

            if (!UploadedFile.TryCreateFromBase64String(requestDTO.File.Name, requestDTO.File.Base64, out var uploadedFile))
            {
                return Results.BadRequest(new FailureDTO("Не удалось десериализовать тело файла"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByDocumentIdAsync(folderId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateFileInTheFolder(user, folderId, uploadedFile, requestDTO.Title, requestDTO.Description);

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
