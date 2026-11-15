using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.Generators.CodeWriters
{
    internal static class CommonExpressions
    {
        /// <summary>
        /// Создать массив строк из одного заданного элемента
        /// </summary>
        public static ExpressionSyntax CreateStringArray(string item)
        {
            // тип массива
            var arrayType = ArrayType(PredefinedType(Token(SyntaxKind.StringKeyword)))
                .AddRankSpecifiers(ArrayRankSpecifier());

            // Инициализатор массива
            var initializer = InitializerExpression(
                SyntaxKind.ArrayInitializerExpression,
                SingletonSeparatedList<ExpressionSyntax>(
                    LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(item))
                )
            );

            return ArrayCreationExpression(arrayType, initializer);
        }
    }
}
