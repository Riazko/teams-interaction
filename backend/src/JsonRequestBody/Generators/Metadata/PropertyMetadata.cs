using JsonRequestBody.Generators.CodeWriters;
using Microsoft.CodeAnalysis;

namespace JsonRequestBody.Generators.Metadata
{
    internal record PropertyMetadata
    {
        public PropertyMetadata(Location location, string name, string baseTypeName, string jsonName, bool isNullable, bool isCollection, bool isNested, string? parserVariableName)
        {
            Location = location;
            PropertyName = name;
            BaseTypeName = baseTypeName;
            JsonPropertyName = jsonName;
            IsNullable = isNullable;
            IsCollection = isCollection;
            IsNested = isNested;
        }

        /// <summary>
        /// Оригинальное имя свойства в классе
        /// </summary>
        public string PropertyName { get; }

        /// <summary>
        /// Имя типа данных
        /// </summary>
        /// <remarks>
        /// Для List&lt;int&gt; это "int";<br/>Для AddressDto[] это "AddressDto"
        /// </remarks>
        public string BaseTypeName { get; }

        /// <summary>
        /// Имя поля в json
        /// </summary>
        public string JsonPropertyName { get; }

        /// <summary>
        /// Допускает значение null
        /// </summary>
        public bool IsNullable { get; }

        /// <summary>
        /// Является массивом или списком?
        /// </summary>
        public bool IsCollection { get; }

        /// <summary>
        /// Флаг, что этот тип является сложным типом, нужнающемся в собственном парсере данных
        /// </summary>
        /// <remarks>
        /// При наличии одновременно с ним флага IsVogenValueObject будет использован метод соответствующего ValueObject вместо поиска парсера
        /// </remarks>
        public bool IsNested { get; }

        /// <summary>
        /// Флаг, что это тип, реализованный библиотекой Vogen
        /// </summary>
        public bool IsVogenValueObject { get; set; }

        /// <summary>
        /// Базовый тип внутри Vogen ValueObject (например, "int")
        /// </summary>
        public string? VogenUnderlyingTypeName { get; set; }

        public SupportedPropertyTypeKind TypeKind
        {
            get
            {
                if (IsVogenValueObject)
                {
                    return SupportedPropertyTypeKind.Vogen;
                }

                return BaseTypeName switch
                {
                    "short" or "System.Int16" or "global::System.Int16" => SupportedPropertyTypeKind.Short,
                    "int" or "System.Int32" or "global::System.Int32" => SupportedPropertyTypeKind.Int,
                    "long" or "System.Int64" or "global::System.Int64" => SupportedPropertyTypeKind.Long,
                    "float" or "System.Single" or "global::System.Single" => SupportedPropertyTypeKind.Float,
                    "double" or "System.Double" or "global::System.Double" => SupportedPropertyTypeKind.Double,
                    "string" or "System.String" or "global::System.String" => SupportedPropertyTypeKind.String,
                    "Guid" or "System.Guid" or "Guid" or "global::System.Guid" => SupportedPropertyTypeKind.Guid,
                    "DateTime" or "System.DateTime" or "global::System.DateTime" => SupportedPropertyTypeKind.DateTime,
                    "DateOnly" or "System.DateOnly" or "global::System.DateOnly" => SupportedPropertyTypeKind.DateOnly,
                    "TimeOnly" or "System.TimeOnly" or "global::System.TimeOnly" => SupportedPropertyTypeKind.TimeOnly,
                    _ => SupportedPropertyTypeKind.ComplexObject, // Все остальное считаем вложенным классом
                };
            }
        }

        /// <summary>
        /// Локация в исходном коде (для подчеркивания ошибок, связанных с генерацией кода для этого свойства)
        /// </summary>
        public Location Location { get; }
    }
}
