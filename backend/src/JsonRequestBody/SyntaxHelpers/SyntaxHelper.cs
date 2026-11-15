using JsonRequestBody.SyntaxHelpers.Extensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers
{
    internal static class SyntaxHelper
    {
        /// <summary>
        /// Объявление переменной без явного указания типа (через var): <code>var variable = value;</code>
        /// </summary>
        public static (LocalDeclarationStatementSyntax Statement, IdentifierNameSyntax Reference) DeclareVariable(string name, ExpressionSyntax initializer)
        {
            var identifier = Identifier(name);

            var statement = LocalDeclarationStatement(
                VariableDeclaration(IdentifierName("var"))
                .WithVariables(
                    SingletonSeparatedList(
                        VariableDeclarator(identifier)
                        .WithInitializer(EqualsValueClause(initializer))
                    )
                )
            );

            var reference = IdentifierName(identifier);

            return (statement, reference);
        }

        /// <summary>
        /// Создать встроенную out-переменную для вызова метода: out var name
        /// </summary>
        /// <returns>
        /// OutReference: готовый аргумент для передачи в метод.<br/>
        /// Reference: ссылка на созданную переменную для использования ниже по коду.
        /// </returns>
        public static (ArgumentSyntax Argument, IdentifierNameSyntax Reference) DeclareInlineOutParameter(string name)
        {
            var identifier = Identifier(name);

            // 1. Строим выражение объявления: var name
            var declaration = DeclarationExpression(
                IdentifierName("var"), // Используем var для неявной типизации компилятором
                SingleVariableDesignation(identifier)
            );

            // 2. Оборачиваем его в узел аргумента с ключевым словом out: out var name
            var outArgument = Argument(declaration)
                .WithRefOrOutKeyword(Token(SyntaxKind.OutKeyword));

            // 3. Создаем обычную ссылку для последующего использования в коде
            var reference = IdentifierName(identifier);

            return (outArgument, reference);
        }

        #region Списки (SeparatedSyntaxList)

        /// <summary>
        /// Превращает коллекцию выражений в аргументы метода: (arg1, arg2)
        /// </summary>
        public static ArgumentListSyntax AsArguments(this IEnumerable<ExpressionSyntax> expressions)
        {
            return ArgumentList(SeparatedList(expressions.Select(Argument)));
        }

        /// <summary>
        /// Превращает коллекцию параметров в объявление параметров метода: (int x, string y)
        /// </summary>
        public static ParameterListSyntax AsParameters(this IEnumerable<ParameterSyntax> parameters)
        {
            return ParameterList(SeparatedList(parameters));
        }

        /// <summary>
        /// Обобщенный хелпер для быстрого создания разделенного списка элементов
        /// </summary>
        public static SeparatedSyntaxList<T> ToSeparatedList<T>(this IEnumerable<T> nodes) where T : SyntaxNode
        {
            return SeparatedList(nodes);
        }

        #endregion

        #region Файлы, Классы, Usings

        /// <summary>
        /// Обертка класса в Namespace (поддерживает старый синтаксис со скобками)
        /// </summary>
        public static NamespaceDeclarationSyntax WrapInNamespace(this ClassDeclarationSyntax classDecl, string namespaceName)
        {
            return NamespaceDeclaration(ParseName(namespaceName))
                .WithMembers(SingletonList<MemberDeclarationSyntax>(classDecl));
        }

        /// <summary>
        /// Создание файла (CompilationUnit) из одного класса и набора юзингов
        /// </summary>
        public static CompilationUnitSyntax AsFileCompilationUnit(this ClassDeclarationSyntax classDecl, IEnumerable<string> usings)
        {
            var usingDirectives = usings.Select(u => u.AsUsing()).ToSyntaxList();

            return CompilationUnit()
                .WithUsings(usingDirectives)
                .WithMembers(SingletonList<MemberDeclarationSyntax>(classDecl))
                .NormalizeWhitespace(); // Важно! Автоматически расставляет правильные отступы
        }

        /// <summary>
        /// Вспомогательный метод для конвертации IEnumerable в SyntaxList
        /// </summary>
        public static SyntaxList<T> ToSyntaxList<T>(this IEnumerable<T> nodes) where T : SyntaxNode
        {
            return List(nodes);
        }

        #endregion

        /// <summary>
        /// Превращает строку в синтаксический литерал
        /// </summary>
        public static LiteralExpressionSyntax AsLiteral(this string value) => LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(value));

        /// <summary>
        /// Превращает int в синтаксический литерал
        /// </summary>
        public static LiteralExpressionSyntax AsLiteral(this int value) => LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value));

        /// <summary>
        /// Превращает bool в синтаксический литерал
        /// </summary>
        public static LiteralExpressionSyntax AsLiteral(this bool value) => LiteralExpression(value ? SyntaxKind.TrueLiteralExpression : SyntaxKind.FalseLiteralExpression);

        public static LiteralExpressionSyntax DefaultValue() => LiteralExpression(SyntaxKind.DefaultLiteralExpression);

        public static LiteralExpressionSyntax NullValue() => LiteralExpression(SyntaxKind.NullLiteralExpression);
    }
}
