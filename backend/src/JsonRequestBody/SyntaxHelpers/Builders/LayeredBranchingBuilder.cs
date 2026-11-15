using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Builders
{
    internal class LayeredBranchingBuilder
    {
        private class ValidationLayer(ExpressionSyntax condition)
        {
            public ExpressionSyntax Condition { get; } = condition;
            public List<StatementSyntax> OnSuccess { get; } = [];
            public List<StatementSyntax> OnElse { get; } = [];
        }

        private readonly List<ValidationLayer> _layers = [];
        private readonly List<StatementSyntax> _finalDeepestBody = [];

        private LayeredBranchingBuilder() { }

        public static LayeredBranchingBuilder Create() => new();

        /// <summary>
        /// Добавляет новый уровень вложенности со своим условием и веткой Else
        /// </summary>
        /// <param name="condition">Условие для прохода дальше</param>
        /// <param name="orElse">Что делать, если условие НЕ выполнилось (блок else для этого уровня)</param>
        public LayeredBranchingBuilder AddLayer(ExpressionSyntax condition, params StatementSyntax[] orElse)
        {
            var layer = new ValidationLayer(condition);

            foreach (var part in orElse)
            {
                if (part is BlockSyntax block)
                {
                    layer.OnElse.AddRange(block.Statements);
                }
                else
                {
                    layer.OnElse.Add(part);
                }
            }

            _layers.Add(layer);
            return this;
        }

        /// <summary>
        /// Задает код, который выполнится в самом центре, если ВСЕ условия слоев верны
        /// </summary>
        public LayeredBranchingBuilder DoAtTheEnd(params StatementSyntax[] finalActions)
        {
            foreach (var part in finalActions)
            {
                if (part is BlockSyntax block)
                {
                    _finalDeepestBody.AddRange(block.Statements);
                }
                else
                {
                    _finalDeepestBody.Add(part);
                }
            }
            return this;
        }

        public IfStatementSyntax Build()
        {
            if (_layers.Count == 0)
            {
                throw new InvalidOperationException("Необходимо добавить хотя бы один слой через AddLayer");
            }

            // Начинаем сборку снизу вверх. Самая глубокая точка — это финальный успешный код.
            StatementSyntax currentInnerContent = Block(_finalDeepestBody);

            // Идем от внутренних слоев к внешним
            for (int i = _layers.Count - 1; i >= 0; i--)
            {
                var layer = _layers[i];

                // Собираем If для текущего уровня
                var ifNode = IfStatement(layer.Condition, Block(currentInnerContent));

                // Если для этого уровня задан блок else, прикрепляем его
                if (layer.OnElse.Count > 0)
                {
                    ifNode = ifNode.WithElse(ElseClause(Block(layer.OnElse)));
                }

                // Теперь этот собранный IF (вместе со своим else) становится 
                // внутренним содержимым (успешным сценарием) для более верхнего уровня.
                currentInnerContent = ifNode;
            }

            return (IfStatementSyntax)currentInnerContent;
        }
    }
}
