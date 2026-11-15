using System.Collections.Generic;
using System.Text.Json;

namespace JsonRequestBody
{
    public interface IJsonRequestBodyParser<T>
    {
        T? Parse(JsonElement element, Dictionary<string, string> errors, ParsingContext? context = null);
    }
}
