using TeamProject.Domain.ValueObjects.Converters;

namespace TeamProject.Domain.ValueObjects.Document
{
    [JsonConverter(typeof(DocumentIdJsonConverter))]
    public sealed class DocumentId : IEquatable<DocumentId>, IValueObject<DocumentId, Guid>
    {
        public DocumentId()
        {
            Value = Guid.NewGuid();
        }

        public DocumentId(Guid value)
        {
            if (value == default)
            {
                throw new ArgumentException("Invalid document identifier");
            }

            Value = value;
        }

        public Guid Value { get; }

        public static DocumentId Create(Guid value) => new(value);

        public override string ToString()
        {
            return Value.ToString();
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as DocumentId);
        }

        public bool Equals(DocumentId? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(DocumentId? left, DocumentId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(DocumentId? left, DocumentId? right) => !(left is null ? right is null : left.Equals(right));

        internal class DocumentIdJsonConverter : GuidValueObjectJsonConverter<DocumentId>
        {
            public DocumentIdJsonConverter() : base(x => new DocumentId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out DocumentId? result) => ValueObjectParser.TryParse<DocumentId, Guid>(value, out result);

        public static bool Validate(Guid value, out string? errorMessage)
        {
            errorMessage = null;
            return true;
        }
    }
}
