using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class DeleteDocumentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/documents/{documentId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("documents")
                .WithSummary("Удалить документ")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] DocumentId documentId,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByDocumentIdAsync(documentId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var document = projectInstance.Documents.Single(x => x.Id == documentId);

            var availability = projectInstance.CanDeleteDocument(user, document);

            if (!availability.IsAvailable)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            projectInstance.DeleteDocument(user.Guid, documentId);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
