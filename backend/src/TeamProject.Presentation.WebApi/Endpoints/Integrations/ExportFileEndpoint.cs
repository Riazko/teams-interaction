using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Integrations
{
    internal class ExportFileEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/integrations/documents/{docId}/download", HandleAsync)
                .AllowAnonymous()
                .WithTags("integrations")
                .WithSummary("Скачать файл")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] DocumentId docId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var fileDoc = await dbContext.GetFileDocumentByIdAsync(docId, cancellationToken);

            return fileDoc is not null ? Results.File(fileDoc.Content, "application/octet-stream", fileDoc.Name) : Results.NotFound();
        }
    }
}
