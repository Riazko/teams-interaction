using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class DeleteNotificationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/telegram/messages/{messageId}", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status204NoContent);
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

            notification.MarkAsSent();

            await notificationRepository.UpdateAsync(notification, cancellationToken);

            return Results.NoContent();
        }
    }
}
