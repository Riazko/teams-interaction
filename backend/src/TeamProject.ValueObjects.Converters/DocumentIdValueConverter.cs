using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class DocumentIdValueConverter : ValueConverter<DocumentId, Guid>
    {
        public DocumentIdValueConverter() : base(x => x.Value, x => new DocumentId(x))
        {
        }
    }
}
