using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Notification;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class NotificationTypeValueConverter : ValueConverter<NotificationType, int>
    {
        public NotificationTypeValueConverter() : base(x => x.Id, x => NotificationType.Create(x))
        {
        }
    }
}
