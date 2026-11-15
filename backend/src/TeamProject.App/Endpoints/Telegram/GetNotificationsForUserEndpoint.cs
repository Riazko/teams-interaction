using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Endpoints.Telegram.DTO;
using TeamProject.App.Repositories;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetNotificationsForUserEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/users/{userId}/messages", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<NotificationDTO>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] UserGuid userId,
            INotificationRepository notificationRepository,
            CancellationToken cancellationToken)
        {
            var notifications = await notificationRepository.GetByUserIdAsync(userId, cancellationToken);

            return Results.Ok(notifications.Select(x => new NotificationDTO(x.Id, x.AdresseeId, x.TypeId, x.WorkspaceId, x.Message)));
        }
    }
}
