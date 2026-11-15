namespace TeamProject.Domain.ValueObjects.Converters.Json
{
    internal abstract class StringValueObjectJsonConverter<T> : JsonConverter<T>
    {
        private readonly Func<string, T> _factory;
        private readonly Func<T, string> _extractor;

        protected StringValueObjectJsonConverter(Func<string, T> factory, Func<T, string> extractor) => (_factory, _extractor) = (factory, extractor);

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => _factory(reader.GetString() ?? string.Empty);

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteStringValue(_extractor(value));
    }
}
