namespace TeamProject.Domain.ValueObjects.Converters.Json
{
    internal abstract class LongValueObjectJsonConverter<T> : JsonConverter<T>
    {
        private readonly Func<long, T> _factory;
        private readonly Func<T, long> _extractor;

        protected LongValueObjectJsonConverter(Func<long, T> factory, Func<T, long> extractor) => (_factory, _extractor) = (factory, extractor);

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => _factory(reader.GetInt64());

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteNumberValue(_extractor(value));
    }
}
