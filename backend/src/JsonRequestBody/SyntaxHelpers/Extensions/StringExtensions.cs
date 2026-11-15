using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Extensions
{
    internal static class StringExtensions
    {
        /// <summary>
        /// Создает лямбду с одним параметром: paramName => bodyExpression
        /// </summary>
        public static SimpleLambdaExpressionSyntax AsLambda(this string paramName, ExpressionSyntax bodyExpression)
        {
            return SimpleLambdaExpression(
                Parameter(Identifier(paramName)),
                bodyExpression
            );
        }

        /// <summary>
        /// Создает лямбду со стейтментом: paramName => { bodyStatement; }
        /// </summary>
        public static SimpleLambdaExpressionSyntax AsLambda(this string paramName, StatementSyntax bodyStatement)
        {
            var block = bodyStatement is BlockSyntax b ? b : Block(bodyStatement);
            return SimpleLambdaExpression(
                Parameter(Identifier(paramName)),
                block
            );
        }

        /// <summary>
        /// Создание using: <code>using Namespace;</code>
        /// </summary>
        public static UsingDirectiveSyntax AsUsing(this string namespaceName)
        {
            return UsingDirective(ParseName(namespaceName));
        }
    }
}
