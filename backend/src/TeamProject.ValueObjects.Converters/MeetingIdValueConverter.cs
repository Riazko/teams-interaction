using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Meeting;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class MeetingIdValueConverter : ValueConverter<MeetingId, Guid>
    {
        public MeetingIdValueConverter() : base(x => x.Value, x => new MeetingId(x))
        {
        }
    }
}
