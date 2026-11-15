using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class SetOfDocumentIdValueConverter : ValueConverter<HashSet<DocumentId>, string?>
    {
        public SetOfDocumentIdValueConverter() : base(
            x => string.Join(',', x.Select(static docId => docId.ToString())),
            static x => string.IsNullOrWhiteSpace(x) ? new HashSet<DocumentId>() : x.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(x => new DocumentId(Guid.Parse(x))).ToHashSet())
        {
        }
    }
}
