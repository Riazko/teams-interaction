using Microsoft.CodeAnalysis;
using System.Linq;

namespace JsonRequestBody.Generators.Helpers
{
    internal static class JsonFieldName
    {
        /// <summary>
        /// Получить имя поля json для заданного свойства класса/структуры<br/>
        /// Если у свойства имеется атрибут JsonPropertyName из пространства имен System.Text.Json, то используется значение этого атрибута<br/>
        /// По-умолчанию используется конвертация в camelCase
        /// </summary>
        public static string Get(IPropertySymbol propertySymbol)
        {
            var attribute = propertySymbol.GetAttributes()
                .FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == "System.Text.Json.Serialization.JsonPropertyNameAttribute");

            if (attribute is not null && 0 < attribute.ConstructorArguments.Length)
            {
                var customName = attribute.ConstructorArguments[0].Value as string;

                if (!string.IsNullOrEmpty(customName))
                {
                    return customName!;
                }
            }

            string propertyName = propertySymbol.Name;

            return string.IsNullOrEmpty(propertyName) ? propertyName : char.ToLowerInvariant(propertyName[0]) + propertyName.Substring(1);
        }
    }
}
