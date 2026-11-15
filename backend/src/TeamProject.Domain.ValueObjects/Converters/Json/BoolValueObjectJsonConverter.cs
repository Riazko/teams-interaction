namespace TeamProject.Domain.ValueObjects.Converters.Json
{
    internal abstract class BoolValueObjectJsonConverter<T> : JsonConverter<T>
    {
        private readonly Func<bool, T> _factory;
        private readonly Func<T, bool> _extractor;

        protected BoolValueObjectJsonConverter(Func<bool, T> factory, Func<T, bool> extractor) => (_factory, _extractor) = (factory, extractor);

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => _factory(reader.GetBoolean());

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteBooleanValue(_extractor(value));
    }
}
