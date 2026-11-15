using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Documents
{
    public class ChangeDocumentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/documents/{documentId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("documents");
        }

        private class ChangeDocumentDTO
        {
            public string Title { get; set; } = null!;

            public string? Description { get; set; }

            //[ValidateUrl(ErrorMessage = "Некорректный формат URL")]
            public string? Link { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] DocumentId documentId,
            [FromBody] ChangeDocumentDTO requestDto,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByDocumentIdAsync(documentId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var document = projectInstance.Documents.Single(x => x.Id == documentId);

            var availability = projectInstance.CanChangeDocument(user, document);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            try
            {
                document.SetTitleAndDescription(requestDto.Title, requestDto.Description);

                if (document.IsLink)
                {
                    if (string.IsNullOrWhiteSpace(requestDto.Link))
                    {
                        throw new ArgumentException("The document link field must have a non-empty value");
                    }

                    document.ChangeLinkUrl(requestDto.Link);
                }
            }
            catch (ArgumentException e)
            {
                return Results.BadRequest(new FailureDTO(e.Message));
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
