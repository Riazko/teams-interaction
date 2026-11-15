using Microsoft.CodeAnalysis;

namespace JsonRequestBody.Generators
{
    public static class Diagnostics
    {
        public static readonly DiagnosticDescriptor UnsupportedType = new(
            id: "JSONGEN001",
            title: "Unsupported property type",
            messageFormat: "Type '{0}' is not supported by the JsonRequestBodyParser class",
            category: "JsonParserGenerator",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true,
            description: "The generator does not know how to process this type of data.");
    }
}
