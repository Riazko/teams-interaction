using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.App.DTO.Outgoing.Shared
{
    public class DateRangeDTO
    {
        public DateRangeDTO(DateOnly beginning, DateOnly ending)
        {
            Beginning = beginning;
            Ending = ending;
        }

        public DateRangeDTO(DateRange dateRange)
        {
            Beginning = dateRange.Beginning;
            Ending = dateRange.Ending;
        }

        public DateOnly Beginning { get; }
        public DateOnly Ending { get; }
    }
}
