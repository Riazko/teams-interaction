using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Endpoints.Telegram.DTO
{
    internal record NotificationDTO(Guid Id, UserGuid UserId, NotificationType TypeId, InstanceId WorkspaceId, string Message);
}
