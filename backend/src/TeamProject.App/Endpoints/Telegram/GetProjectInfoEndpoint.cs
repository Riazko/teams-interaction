using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetProjectInfoEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/projects/{instanceId}", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(ProjectInstanceForTheBotDTO));
        }

        private record ProjectInstanceForTheBotDTO(string Title, InstanceNumber InstanceNumber, string? Description);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var instance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            return instance is not null
                ? Results.Ok(new ProjectInstanceForTheBotDTO(instance.Project.Title, instance.Number, instance.Project.Description))
                : Results.NotFound();
        }
    }
}
