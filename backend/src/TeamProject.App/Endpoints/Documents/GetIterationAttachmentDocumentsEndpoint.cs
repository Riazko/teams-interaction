using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services.DocumentServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Documents
{
    public class GetIterationAttachmentDocumentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/iterations/{iterationId}/documents/attachments", HandleAsync)
                .RequireAuthorization();
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            IAuthenticatedUser user,
            [FromServices] GetDocumentsService service,
            CancellationToken cancellationToken)
        {
            var result = await service.GetIterationAttachmentDocumentsAsync(user, iterationId, cancellationToken);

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
