using System.Text.Json;

namespace JsonWriterExtensions
{
    public static class JsonWriterExtensionMethods
    {
        /// <summary>
        /// Обертка для объекта
        /// </summary>
        public static JsonObjectScope WriteObject(this Utf8JsonWriter writer, string propertyName)
        {
            writer.WriteStartObject(propertyName);

            return new JsonObjectScope(writer);
        }

        /// <summary>
        /// Обертка для объекта без имени свойства (например, корень JSON или элемент массива)
        /// </summary>
        public static JsonObjectScope WriteObject(this Utf8JsonWriter writer)
        {
            writer.WriteStartObject();

            return new JsonObjectScope(writer);
        }

        /// <summary>
        /// Обертка для массива
        /// </summary>
        public static JsonArrayScope WriteArray(this Utf8JsonWriter writer, string propertyName)
        {
            writer.WriteStartArray(propertyName);

            return new JsonArrayScope(writer);
        }

        /// <summary>
        /// Обертка для массива без имени свойства
        /// </summary>
        public static JsonArrayScope WriteArray(this Utf8JsonWriter writer)
        {
            writer.WriteStartArray();

            return new JsonArrayScope(writer);
        }
    }
}
