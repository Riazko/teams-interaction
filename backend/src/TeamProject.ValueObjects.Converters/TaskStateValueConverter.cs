using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class TaskStateValueConverter : ValueConverter<TaskState, int>
    {
        public TaskStateValueConverter() : base(x => x.GetValue(), x => TaskState.Parse(x))
        {
        }
    }
}
