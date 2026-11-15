using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class IterationIdValueConverter : ValueConverter<IterationId, int>
    {
        public IterationIdValueConverter() : base(x => x.Value, x => new IterationId(x))
        {
        }
    }
}
