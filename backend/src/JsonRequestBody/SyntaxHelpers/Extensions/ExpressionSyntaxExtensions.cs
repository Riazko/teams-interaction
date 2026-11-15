using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Extensions
{
    internal static class ExpressionSyntaxExtensions
    {
        /// <summary>
        /// Превратить выражение в стейтмент с точкой с запятой
        /// </summary>
        public static ExpressionStatementSyntax AsStatement(this ExpressionSyntax expression) => ExpressionStatement(expression);

        /// <summary>
        /// Создать аргумент из выражения
        /// </summary>
        public static ArgumentSyntax AsArgument(this ExpressionSyntax expression) => Argument(expression);

        /// <summary>
        /// Доступ к свойству или полю: <code>instance.Property</code>
        /// </summary>
        public static MemberAccessExpressionSyntax AccessMember(this ExpressionSyntax expression, string name)
        {
            return MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                expression,
                IdentifierName(name)
            );
        }

        /// <summary>
        /// Вызов метода экземпляра: <code>instance.Method(arg1, ...argN)</code>
        /// </summary>
        public static InvocationExpressionSyntax CallMethod(this ExpressionSyntax expression, string name, params ArgumentSyntax[] args)
        {
            return InvocationExpression(
                expression.AccessMember(name),
                ArgumentList(SeparatedList(args))
            );
        }

        /// <summary>
        /// Прямое приведение типов (Cast): <code>(TargetType)expression</code>
        /// </summary>
        public static CastExpressionSyntax CastTo(this ExpressionSyntax expression, TypeSyntax targetType)
        {
            return CastExpression(targetType, expression);
        }

        /// <summary>
        /// Безопасное приведение через оператор 'as': <code>expression as TargetType</code>
        /// </summary>
        public static BinaryExpressionSyntax AsType(this ExpressionSyntax expression, TypeSyntax targetType)
        {
            return BinaryExpression(
                SyntaxKind.AsExpression,
                expression,
                targetType
            );
        }

        /// <summary>
        /// Проверка типа через оператор 'is': <code>expression is TargetType</code>
        /// </summary>
        public static BinaryExpressionSyntax IsType(this ExpressionSyntax expression, TypeSyntax targetType)
        {
            return BinaryExpression(
                SyntaxKind.IsExpression,
                expression,
                targetType
            );
        }

        /// <summary>
        /// Сравнение "больше" ( > )
        /// </summary>
        public static BinaryExpressionSyntax IsGreaterThan(this ExpressionSyntax left, int right) => BinaryExpression(SyntaxKind.GreaterThanExpression, left, right.AsLiteral());

        /// <summary>
        /// Сравнение "меньше" ( > )
        /// </summary>
        public static BinaryExpressionSyntax IsLessThan(this ExpressionSyntax left, int right) => BinaryExpression(SyntaxKind.LessThanExpression, left, right.AsLiteral());

        /// <summary>
        /// Сравнение на равенство ( == )
        /// </summary>
        public static BinaryExpressionSyntax IsEqualTo(this ExpressionSyntax left, ExpressionSyntax right) => BinaryExpression(SyntaxKind.EqualsExpression, left, right);

        /// <summary>
        /// Проверка на null ( is null )
        /// </summary>
        public static IsPatternExpressionSyntax IsNull(this ExpressionSyntax reference) => IsPatternExpression(reference, ConstantPattern(LiteralExpression(SyntaxKind.NullLiteralExpression)));

        /// <summary>
        /// Быстрое создание условия: <code>if (condition)<br/>{<br/>  trueStatement;<br/>}</code>
        /// </summary>
        public static IfStatementSyntax AsIf(this ExpressionSyntax condition, StatementSyntax trueStatement)
        {
            // Если передан не блок, для безопасности и красоты C# кода можно обернуть в { }
            var thenBlock = trueStatement is BlockSyntax ? trueStatement : Block(trueStatement);
            return IfStatement(condition, thenBlock);
        }

        /// <summary>
        /// Создание полного условия: <code>if (condition)<br/>{<br/>  trueStatement;<br/>}<br/>else<br/>{<br/>  falseStatement;<br/>}</code>
        /// </summary>
        public static IfStatementSyntax AsIfElse(this ExpressionSyntax condition, StatementSyntax trueStatement, StatementSyntax falseStatement)
        {
            var thenBlock = trueStatement is BlockSyntax ? trueStatement : Block(trueStatement);
            var elseBlock = falseStatement is BlockSyntax ? falseStatement : Block(falseStatement);

            return IfStatement(condition, thenBlock, ElseClause(elseBlock));
        }
    }
}
