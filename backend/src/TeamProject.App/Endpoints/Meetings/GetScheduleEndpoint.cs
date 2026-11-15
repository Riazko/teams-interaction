using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services.InstanceServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Meetings
{
    public class GetScheduleEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/schedule/{date}", HandleAsync)
                .RequireAuthorization()
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] DateOnly date,
            [FromQuery(Name = "user")] UserGuid[] userIds,
            [FromServices] GetScheduleService handler,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var result = await handler.GetScheduleAsync(user, instanceId, date, userIds, cancellationToken);

            return result.IsSuccess ? Results.Ok(result.Value) : Results.UnprocessableEntity(new FailureDTO(result.Errors));
        }
    }
}
