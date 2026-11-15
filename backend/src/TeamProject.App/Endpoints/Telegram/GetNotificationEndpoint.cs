using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Endpoints.Telegram.DTO;
using TeamProject.App.Repositories;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetNotificationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/messages/{messageId}", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(NotificationDTO));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] Guid messageId,
            INotificationRepository notificationRepository,
            CancellationToken cancellationToken)
        {
            var notification = await notificationRepository.GetByIdAsync(messageId, cancellationToken);

            if (notification is null)
            {
                return Results.NotFound();
            }
            
            return Results.Ok(new NotificationDTO(notification.Id, notification.AdresseeId, notification.TypeId, notification.WorkspaceId, notification.Message));
        }
    }
}
