using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.Generators.CodeWriters
{
    /// <summary>
    /// Генератция выражений, для методов класса JsonElement
    /// </summary>
    internal static class JsonElementMethodBuilder
    {
        /// <summary>
        /// Создание выражения вида: <code>jsonElement.TryGetProperty(propertyName, out var foundJsonElement)</code>
        /// </summary>
        /// <param name="jsonElementVarName">Имя переменной, содержащей экземпляр класса JsonElement
        /// <param name="propertyName">Имя свойства в json, которое требуется получить</param>
        /// <param name="foundJsonElementVarName">Имя переменной, в которую будет записан найденный по заданному имени JsonElement</param>
        /// <returns></returns>
        public static ExpressionSyntax JsonElementTryGetProperty(string jsonElementVarName, string propertyName, string foundJsonElementVarName)
        {
            var methodAccess = MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                IdentifierName(jsonElementVarName),
                IdentifierName("TryGetProperty")
            );

            var arg1 = Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(propertyName)));

            var arg2var = DeclarationExpression(IdentifierName("var"), SingleVariableDesignation(Identifier(foundJsonElementVarName)));

            var arg2 = Argument(arg2var).WithRefOrOutKeyword(Token(SyntaxKind.OutKeyword));

            return InvocationExpression(methodAccess)
                .AddArgumentListArguments(arg1, arg2);
        }

        public static ExpressionSyntax JsonElementTryGetConcreteValue(string jsonElementVarName, string propertyName, string foundJsonElementVarName)
        {
            var methodAccess = MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                IdentifierName(jsonElementVarName),
                IdentifierName("TryGetProperty")
            );

            var arg1 = Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(propertyName)));

            var arg2var = DeclarationExpression(IdentifierName("var"), SingleVariableDesignation(Identifier(foundJsonElementVarName)));

            var arg2 = Argument(arg2var).WithRefOrOutKeyword(Token(SyntaxKind.OutKeyword));

            return InvocationExpression(methodAccess)
                .AddArgumentListArguments(arg1, arg2);
        }
    }
}
