using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services.InstanceServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Workspaces.Pages
{
    public class ResultPageEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/project-result", HandleAsync)
                .RequireAuthorization();
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            IAuthenticatedUser user,
            [FromServices] GetProjectInstanceResultService service,
            CancellationToken cancellationToken)
        {
            var result = await service.GetProjectInstanceResultAsync(user, instanceId, cancellationToken);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }
            else
            {
                var httpCode = result.Status switch
                {
                    Ardalis.Result.ResultStatus.Unauthorized => 401,
                    Ardalis.Result.ResultStatus.Forbidden => 403,
                    Ardalis.Result.ResultStatus.NotFound => 404,
                    Ardalis.Result.ResultStatus.Error => 422,
                    _ => 400,
                };

                return Results.Json(new FailureDTO(result.Errors), statusCode: httpCode);
            }
        }
    }
}
