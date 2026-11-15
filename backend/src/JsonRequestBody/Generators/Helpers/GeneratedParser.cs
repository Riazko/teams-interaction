namespace JsonRequestBody.Generators.Helpers
{
    internal sealed record GeneratedParser
    {
        public GeneratedParser(string interfaceName, string className, string code)
        {
            InterfaceName = interfaceName;
            ClassName = className;
            Code = code;
        }

        /// <summary>
        /// Полное имя интерфейса
        /// </summary>
        public string InterfaceName { get; }

        /// <summary>
        /// Полное имя класса, реализующего интерфейс
        /// </summary>
        public string ClassName { get; }

        /// <summary>
        /// Сгенерированный исходный код
        /// </summary>
        public string Code { get; }
    }
}
