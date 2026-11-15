using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetCuratorEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/projects/{instanceId}/curator", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(CuratorForTheBotDTO));
        }

        private record CuratorForTheBotDTO(UserGuid UserId, string Fullname);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var instance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (instance is not null && instance.ThematicGroups.Main.CuratorId is not null)
            {
                var user = await instance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                if (user is not null)
                {
                    return Results.Ok(new CuratorForTheBotDTO(user.Guid, user.FullName));
                }
            }
            return Results.NotFound();
        }
    }
}
