using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateFolderInIterationAttachFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations/{iterationId}/documents/attachments/folders", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Создать вложенную папку в папке приложений к итерации")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] CreateFolderDTO requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                return Results.BadRequest(new FailureDTO("Не указано название создаваемой папки"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateFolderInTheIterationAttachFolder(user, iterationId, requestDTO.Title, requestDTO.Description);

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
