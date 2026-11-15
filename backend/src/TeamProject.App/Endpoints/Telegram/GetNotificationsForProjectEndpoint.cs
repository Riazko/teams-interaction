using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Endpoints.Telegram.DTO;
using TeamProject.App.Repositories;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetNotificationsForProjectEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/projects/{instanceId}/messages", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<NotificationDTO>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            INotificationRepository notificationRepository,
            CancellationToken cancellationToken)
        {
            var notifications = await notificationRepository.GetByInstanceIdAsync(instanceId, cancellationToken);

            return Results.Ok(notifications.Select(x => new NotificationDTO(x.Id, x.AdresseeId, x.TypeId, x.WorkspaceId, x.Message)));
        }
    }
}
