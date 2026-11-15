using TeamProject.App.Endpoints.Telegram.DTO;
using TeamProject.App.Repositories;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetNotificationsForAllEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/messages", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<NotificationDTO>));
        }

        private static async Task<IResult> HandleAsync(
            INotificationRepository notificationRepository,
            CancellationToken cancellationToken)
        {
            var notifications = await notificationRepository.GetAllAsync(cancellationToken);

            return Results.Ok(notifications.Select(x => new NotificationDTO(x.Id, x.AdresseeId, x.TypeId, x.WorkspaceId, x.Message)));
        }
    }
}
