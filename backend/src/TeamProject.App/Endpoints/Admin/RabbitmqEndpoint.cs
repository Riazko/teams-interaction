using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services;
using TeamProject.Core.Domain.Auth;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Admin
{
    internal class RabbitmqEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapMethods("/api/v2/admin/rabbitmq/unused", ["GET", "DELETE"], HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private const int DEFAULT_DAYS_IDLE = 7;

        private record RabbitMqCleanReport(int QueuesDeleted, int ExchangesDeleted, List<string> QueueNames, List<string> ExchangeNames);

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "days_idle")] int? daysIdle,
            RabbitmqCleanerService service,
            HttpRequest httpRequest,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            if (httpRequest.Method.Equals("get", StringComparison.OrdinalIgnoreCase))
            {
                return Results.Ok(await service.GetUnusedAsync(daysIdle ?? DEFAULT_DAYS_IDLE, cancellationToken));
            }
            else if (httpRequest.Method.Equals("delete", StringComparison.OrdinalIgnoreCase))
            {
                await service.CleanAsync(daysIdle ?? DEFAULT_DAYS_IDLE, cancellationToken);

                return Results.NoContent();
            }
            else
            {
                return Results.StatusCode(StatusCodes.Status501NotImplemented);
            }
        }
    }
}
