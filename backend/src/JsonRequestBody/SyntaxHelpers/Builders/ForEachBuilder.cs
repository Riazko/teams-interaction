using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Builders
{
    internal class ForEachBuilder
    {
        private readonly ExpressionSyntax _collectionExpression;

        private string _itemName = "item";
        private bool _withIndex = false;
        private string _indexName = "i";

        private ForEachBuilder(ExpressionSyntax collectionExpression)
        {
            _collectionExpression = collectionExpression;
        }

        /// <summary>
        /// Точка входа: <code>ForEachBuilder.In(collectionExpression)</code>
        /// </summary>
        public static ForEachBuilder In(ExpressionSyntax collectionExpression)
        {
            return new ForEachBuilder(collectionExpression);
        }

        /// <summary>
        /// Точка входа: <code>ForEachBuilder.In("users")</code>
        /// </summary>
        public static ForEachBuilder In(string collectionVarName)
        {
            return new ForEachBuilder(IdentifierName(collectionVarName));
        }

        /// <summary>
        /// Переопределить имя переменной итератора
        /// </summary>
        /// <remarks>
        /// По-умолчанию используется имя "item"
        /// </remarks>
        public ForEachBuilder As(string itemName)
        {
            _itemName = itemName;
            return this;
        }

        /// <summary>
        /// Добавить счетчик (индекс) перед циклом и его инкремент внутри цикла
        /// </summary>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public ForEachBuilder WithIndex(string indexName = "i")
        {
            _withIndex = true;
            _indexName = indexName;
            return this;
        }

        /// <summary>
        /// Задать тело цикла
        /// </summary>
        /// <remarks>
        /// Вернет готовую к использованию конструкцию языка
        /// </remarks>
        public StatementSyntax Do(params StatementSyntax[] body)
        {
            // 1. Собираем основное тело foreach
            var bodyList = new List<StatementSyntax>(body);

            if (_withIndex)
            {
                // Если нужен индекс, добавляем i++; в самый конец тела цикла
                var increment = ExpressionStatement(
                    PostfixUnaryExpression(
                        SyntaxKind.PostIncrementExpression,
                        IdentifierName(_indexName)
                    )
                );
                bodyList.Add(increment);
            }

            var forEachNode = ForEachStatement(
                IdentifierName("var"),
                Identifier(_itemName),
                _collectionExpression,
                Block(bodyList)
            );

            // 2. Если индекс не нужен — просто возвращаем foreach
            if (!_withIndex)
            {
                return forEachNode;
            }

            // 3. Если индекс нужен — оборачиваем всё в Block и перед foreach объявляем int i = 0;
            var indexDeclaration = LocalDeclarationStatement(
                VariableDeclaration(PredefinedType(Token(SyntaxKind.IntKeyword)))
                    .WithVariables(
                        SeparatedList([
                        VariableDeclarator(Identifier(_indexName))
                            .WithInitializer(EqualsValueClause(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(0))))
                        ])
                    )
            );

            return Block(indexDeclaration, forEachNode);
        }
    }
}
