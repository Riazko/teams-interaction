using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Showcase
{
    public class DownloadShowcaseFileEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/showcase/files/{fileId}/download", HandleAsync)
                .AllowAnonymous()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] DocumentId fileId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var fileDoc = await dbContext.GetFileDocumentByIdAsync(fileId, cancellationToken);

            return fileDoc is not null ? Results.File(fileDoc.Content, "application/octet-stream", fileDoc.Name) : Results.NotFound();
        }
    }
}
