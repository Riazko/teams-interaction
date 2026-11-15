namespace TeamProject.Domain.ValueObjects.Converters.Json
{
    internal abstract class IntValueObjectJsonConverter<T> : JsonConverter<T>
    {
        private readonly Func<int, T> _factory;
        private readonly Func<T, int> _extractor;

        protected IntValueObjectJsonConverter(Func<int, T> factory, Func<T, int> extractor) => (_factory, _extractor) = (factory, extractor);

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => _factory(reader.GetInt32());

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteNumberValue(_extractor(value));
    }
}
