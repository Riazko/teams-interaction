using Microsoft.Extensions.Configuration;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class DownloadFileEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/documents/{documentId}/download", HandleAsync)
                .RequireAuthorization()
                .WithTags("documents")
                .WithSummary("Скачать документ")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] DocumentId documentId,
            IConfiguration configuration,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            string rootPath = configuration["STORAGE_PATH"] ?? throw new NullReferenceException("STORAGE_PATH is not set");

            var projectInstance = await dbContext.GetProjectInstanceByDocumentIdAsync(documentId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var document = projectInstance.Documents.Single(x => x.Id == documentId);

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            if (string.IsNullOrEmpty(document.Filename))
            {
                return Results.NotFound();
            }

            var filepath = document.GetFilePath(rootPath);

            if (!File.Exists(filepath))
            {
                if (document.OldId.HasValue) // TODO: Это поддержка старых идентификаторов до перехода на гуиды. Надо бы файлы тоже переименовать и убрать этот костыль.
                {
                    filepath = document.GetLegacyFilePath(rootPath);

                    if (!File.Exists(filepath))
                    {
                        return Results.NotFound();
                    }
                }
                else
                {
                    return Results.NotFound();
                }
            }

            var fileContent = await File.ReadAllBytesAsync(filepath, cancellationToken);

            return Results.File(fileContent, "application/octet-stream", document.Filename);
        }
    }
}
