using System.Collections.Generic;

namespace JsonRequestBody.Generators.Metadata
{
    /// <summary>
    /// Данные для генерации кода парсера одного класса
    /// </summary>
    internal record ParserMetadata
    {
        public ParserMetadata(string namespaceName, string className, IEnumerable<PropertyMetadata> classProperties, IEnumerable<string> dependencies)
        {
            NamespaceName = namespaceName;
            ClassName = className;
            ClassProperties = classProperties;
            Dependencies = dependencies;
        }

        /// <summary>
        /// Имя пространства имен класса парсера
        /// </summary>
        /// <remarks>
        /// Например, "MyProject.Models"
        /// </remarks>
        public string NamespaceName { get; }

        /// <summary>
        /// Имя класса DTO
        /// </summary>
        public string ClassName { get; }

        /// <summary>
        /// Свойства класса
        /// </summary>
        public IEnumerable<PropertyMetadata> ClassProperties { get; }

        /// <summary>
        /// Коллекция имен классов, встречающихся среди свойств класса, нуждающися в собственном парсере
        /// </summary>
        public IEnumerable<string> Dependencies { get; }
    }
}
