using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetProgramHeadEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/projects/{instanceId}/rop", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(ProgramHeadForTheBotDTO));
        }

        private record ProgramHeadForTheBotDTO(UserGuid UserId, string Fullname);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var instance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (instance is not null && instance.ThematicGroups.Main.Program.ManagerId is not null)
            {
                var user = await instance.ThematicGroups.Main.Program.GetProgramManagerAsync(cancellationToken);

                if (user is not null)
                {
                    return Results.Ok(new ProgramHeadForTheBotDTO(user.Guid, user.FullName));
                }
            }
            return Results.NotFound();
        }
    }
}
