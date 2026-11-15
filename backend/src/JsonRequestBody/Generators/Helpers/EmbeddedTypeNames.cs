namespace JsonRequestBody.Generators.Helpers
{
    /// <summary>
    /// Содержит полные имена поставляемых вместе с генератором типов
    /// </summary>
    internal static class EmbeddedTypeNames
    {
        /// <summary>
        /// Имя маркерного атрибута тела HTTP-запроса в формате JSON
        /// </summary>
        public static readonly string JsonBodyAttribute = $"{typeof(JsonBodyAttribute).Namespace}.{nameof(JsonRequestBody.JsonBodyAttribute)}";

        public static readonly string IJsonRequestBodyParser = $"{typeof(IJsonRequestBodyParser<>).Namespace}.{nameof(JsonRequestBody.IJsonRequestBodyParser<object>)}";

        public static readonly string ParsingContext = $"{typeof(ParsingContext).Namespace}.{nameof(JsonRequestBody.ParsingContext)}";
    }
}
