using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class SetOfGuidValueConverter : ValueConverter<HashSet<Guid>, string?>
    {
        public SetOfGuidValueConverter() : base(
            x => string.Join(',', x.Select(static guid => guid.ToString())),
            static x => string.IsNullOrWhiteSpace(x) ? new HashSet<Guid>() : x.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Guid.Parse).ToHashSet())
        {
        }
    }
}
