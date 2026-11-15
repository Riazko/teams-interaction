using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers
{
    internal static class KnownTypes
    {
        public static readonly TypeSyntax String = PredefinedType(Token(SyntaxKind.StringKeyword));
        public static readonly TypeSyntax Int = PredefinedType(Token(SyntaxKind.IntKeyword));
        public static readonly TypeSyntax Bool = PredefinedType(Token(SyntaxKind.BoolKeyword));
        public static readonly TypeSyntax Long = PredefinedType(Token(SyntaxKind.LongKeyword));
        public static readonly TypeSyntax Float = PredefinedType(Token(SyntaxKind.FloatKeyword));
        public static readonly TypeSyntax Double = PredefinedType(Token(SyntaxKind.DoubleKeyword));
        public static readonly TypeSyntax Decimal = PredefinedType(Token(SyntaxKind.DecimalKeyword));

        public static readonly TypeSyntax Guid = ParseTypeName("global::System.Guid");
        public static readonly TypeSyntax DateTime = ParseTypeName("global::System.DateTime");
        public static readonly TypeSyntax DateOnly = ParseTypeName("global::System.DateOnly");
        public static readonly TypeSyntax TimeOnly = ParseTypeName("global::System.TimeOnly");

        public static readonly TypeSyntax JsonElement = ParseTypeName("global::System.Text.Json.JsonElement");
        public static readonly TypeSyntax JsonValueKindObject = ParseTypeName("global::System.Text.Json.JsonValueKind.Object");
        public static readonly TypeSyntax JsonValueKindArray = ParseTypeName("global::System.Text.Json.JsonValueKind.Array");
        public static readonly TypeSyntax JsonValueKindString = ParseTypeName("global::System.Text.Json.JsonValueKind.String");
        public static readonly TypeSyntax JsonValueKindNumber = ParseTypeName("global::System.Text.Json.JsonValueKind.Number");
        public static readonly TypeSyntax JsonValueKindTrue = ParseTypeName("global::System.Text.Json.JsonValueKind.True");
        public static readonly TypeSyntax JsonValueKindFalse = ParseTypeName("global::System.Text.Json.JsonValueKind.False");
        public static readonly TypeSyntax JsonValueKindNull = ParseTypeName("global::System.Text.Json.JsonValueKind.Null");
    }
}
