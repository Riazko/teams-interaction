using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class TaskIdValueConverter : ValueConverter<TaskId, int>
    {
        public TaskIdValueConverter() : base(x => x.Value, x => new TaskId(x))
        {
        }
    }
}
