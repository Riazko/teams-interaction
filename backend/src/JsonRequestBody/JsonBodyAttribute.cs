using System;

namespace JsonRequestBody
{
    /// <summary>
    /// Указывает, что отмеченный этим атрибутом параметр будет получен из тела запроса, интерпретируя его как JSON
    /// </summary>
    /// <remarks>
    /// Используется вместо атрибута [FromBody]
    /// </remarks>
    [AttributeUsage(AttributeTargets.Parameter)]
    public class JsonBodyAttribute : Attribute
    {

    }
}
