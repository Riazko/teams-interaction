using Microsoft.CodeAnalysis;
using System;

namespace JsonRequestBody.Generators
{
    internal class UnsupportedPropertyTypeException(string unsupportedType, Location? location = null) : Exception($"Тип '{unsupportedType}' не поддерживается генератором.")
    {
        public string UnsupportedType { get; } = unsupportedType;

        public Location? Location { get; } = location;
    }
}
