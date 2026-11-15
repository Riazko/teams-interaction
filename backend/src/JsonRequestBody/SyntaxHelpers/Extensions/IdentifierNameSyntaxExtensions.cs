using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Extensions
{
    internal static class IdentifierNameSyntaxExtensions
    {
        /// <summary>
        /// Присваивание значения переменной: <code>variable = value;</code>
        /// </summary>
        public static ExpressionStatementSyntax Assign(this IdentifierNameSyntax variableReference, ExpressionSyntax value)
        {
            return ExpressionStatement(
                AssignmentExpression(
                    SyntaxKind.SimpleAssignmentExpression,
                    variableReference,
                    value
                )
            );
        }

        /// <summary>
        /// Доступ к элементу коллекции или словаря по ключу/индексу: <code>collection[key]</code>
        /// </summary>
        public static ElementAccessExpressionSyntax AccessKey(this IdentifierNameSyntax collectionReference, ExpressionSyntax key)
        {
            return ElementAccessExpression(
                collectionReference,
                BracketedArgumentList(
                    SingletonSeparatedList(
                        Argument(key)
                    )
                )
            );
        }

        /// <summary>
        /// Запись значения в словарь по ключу: <code>collection[key] = value;</code>
        /// </summary>
        public static ExpressionStatementSyntax AssignKey(this IdentifierNameSyntax collectionReference, ExpressionSyntax key, ExpressionSyntax value)
        {
            return ExpressionStatement(
                AssignmentExpression(
                    SyntaxKind.SimpleAssignmentExpression,
                    collectionReference.AccessKey(key),
                    value
                )
            );
        }

        /// <summary>
        /// Инкремент переменной: <code>variable++;</code>
        /// </summary>
        public static ExpressionStatementSyntax Increment(this IdentifierNameSyntax variableReference)
        {
            return ExpressionStatement(
                PostfixUnaryExpression(
                    SyntaxKind.PostIncrementExpression,
                    variableReference
                )
            );
        }

        /// <summary>
        /// Присвоение значения свойству экземпляра: <code>instance.propertyName = value;</code>
        /// </summary>
        public static ExpressionStatementSyntax AssignProperty(this IdentifierNameSyntax instanceReference, string propertyName, ExpressionSyntax value)
        {
            return ExpressionStatement(
                AssignmentExpression(
                    SyntaxKind.SimpleAssignmentExpression,
                    // Строим обращение к свойству: instance.PropertyName
                    MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression,
                        instanceReference,
                        IdentifierName(propertyName)
                    ),
                    value
                )
            );
        }
    }
}
