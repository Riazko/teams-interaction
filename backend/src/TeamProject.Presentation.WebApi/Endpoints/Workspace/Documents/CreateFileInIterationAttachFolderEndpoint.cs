using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateFileInIterationAttachFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations/{iterationId}/documents/attachments/files", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Создать файл в папке приложений к итерации")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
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

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateFileInTheIterationAttachFolder(user, iterationId, uploadedFile, requestDTO.Title, requestDTO.Description);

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
