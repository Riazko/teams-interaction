using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Participant;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ParticipantIdValueConverter : ValueConverter<ParticipantId, int>
    {
        public ParticipantIdValueConverter() : base(x => x.Value, x => new ParticipantId(x))
        {
        }
    }
}
