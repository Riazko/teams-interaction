using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ListOfStringValueConverter : ValueConverter<List<string>, string?>
    {
        public ListOfStringValueConverter() : base(
            x => string.Join('|', x),
            static x => string.IsNullOrWhiteSpace(x) ? new List<string>() : x.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList())
        {
        }
    }
}
