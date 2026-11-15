using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.Validators;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateLinkInProjectResultFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/documents/results/links", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Создать ссылку на внешний ресурс в папке итогов проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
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

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateLinkInTheProjectResultFolder(user, requestDTO.Link, requestDTO.Title, requestDTO.Description);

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
