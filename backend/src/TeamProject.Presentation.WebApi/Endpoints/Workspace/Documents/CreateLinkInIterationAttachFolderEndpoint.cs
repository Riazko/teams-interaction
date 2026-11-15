using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.Validators;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateLinkInIterationAttachFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations/{iterationId}/documents/attachments/links", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Создать ссылку на внешний ресурс в папке приложений к итерации")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] CreateLinkDTO requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                return Results.BadRequest(new FailureDTO("Не указано название создаваемой ссылки"));
            }

            if (string.IsNullOrEmpty(requestDTO.Link))
            {
                return Results.BadRequest(new FailureDTO("Не указан путь ссылки на внешний ресурс"));
            }

            if (!LinkValidator.IsValid(requestDTO.Link))
            {
                return Results.BadRequest(new FailureDTO("Некорректный формат ссылки на внешний ресурс"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateLinkInTheIterationAttachFolder(user, iterationId, requestDTO.Link, requestDTO.Title, requestDTO.Description);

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
