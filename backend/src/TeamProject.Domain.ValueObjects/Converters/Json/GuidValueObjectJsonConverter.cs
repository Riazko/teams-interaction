namespace TeamProject.Domain.ValueObjects.Converters.Json
{
    internal abstract class GuidValueObjectJsonConverter<T> : JsonConverter<T>
    {
        private readonly Func<Guid, T> _factory;
        private readonly Func<T, Guid> _extractor;

        protected GuidValueObjectJsonConverter(Func<Guid, T> factory, Func<T, Guid> extractor) => (_factory, _extractor) = (factory, extractor);

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => _factory(reader.GetGuid());

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteStringValue(_extractor(value));
    }
}
