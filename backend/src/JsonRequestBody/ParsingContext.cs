namespace JsonRequestBody
{
    public readonly struct ParsingContext(string path)
    {
        public string Path { get; } = path;

        /// <summary>
        /// Корневой контекст
        /// </summary>
        public static ParsingContext Root => new(string.Empty);

        /// <summary>
        /// Метод для перехода на уровень глубже (для объектов)
        /// </summary>
        public ParsingContext AppendProperty(string propertyName)
        {
            return new ParsingContext(string.IsNullOrEmpty(Path) ? propertyName : $"{Path}.{propertyName}");
        }

        /// <summary>
        /// Метод для переходов по индексам (для массивов)
        /// </summary>
        public ParsingContext AppendIndex(int index)
        {
            return new ParsingContext($"{Path}[{index}]");
        }
    }
}
