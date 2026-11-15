using JsonRequestBody.SyntaxHelpers.Extensions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Builders
{
    internal class IfElseBuilder
    {
        public interface IInitialStage
        {
            IConditionStage AddCondition(ExpressionSyntax condition);
        }

        public interface IConditionStage
        {
            IThenStage Then(params StatementSyntax[] bodyParts);
        }

        public interface IThenStage : IBranchTarget
        {
            IConditionStage AddCondition(ExpressionSyntax condition);
            IBranchTarget Else(params StatementSyntax[] bodyParts);
        }

        public interface IBranchTarget
        {
            IfStatementSyntax Build();
        }

        private readonly List<(ExpressionSyntax Condition, List<StatementSyntax> Body)> _branches = [];
        private readonly List<StatementSyntax> _elseBody = [];

        private IfElseBuilder()
        {
            // private constructor
        }

        private IConditionStage AddBranch(ExpressionSyntax condition)
        {
            return new ConditionStage(this, condition);
        }

        public static IInitialStage Create()
        {
            var builder = new IfElseBuilder();

            return new InitialStage(builder);
        }

        private class InitialStage(IfElseBuilder builder) : IInitialStage
        {
            public IConditionStage AddCondition(ExpressionSyntax condition) => builder.AddBranch(condition);
        }

        private class ConditionStage(IfElseBuilder builder, ExpressionSyntax condition) : IConditionStage
        {
            public IThenStage Then(params StatementSyntax[] bodyParts)
            {
                var bodyList = new List<StatementSyntax>();
                foreach (var part in bodyParts)
                {
                    if (part is BlockSyntax block) bodyList.AddRange(block.Statements);
                    else bodyList.Add(part);
                }

                builder._branches.Add((condition, bodyList));
                return new ThenStage(builder);
            }
        }

        private class ThenStage(IfElseBuilder builder) : IThenStage
        {
            public IConditionStage AddCondition(ExpressionSyntax condition) => builder.AddBranch(condition);

            public IBranchTarget Else(params StatementSyntax[] bodyParts)
            {
                foreach (var part in bodyParts)
                {
                    if (part is BlockSyntax block) builder._elseBody.AddRange(block.Statements);
                    else builder._elseBody.Add(part);
                }
                return this;
            }

            public IfStatementSyntax Build() => builder.ConstructAST();
        }

        private IfStatementSyntax ConstructAST()
        {
            if (_branches.Count == 0)
            {
                throw new InvalidOperationException("Необходимо добавить хотя бы одно условие");
            }

            // Else-блок (если он есть)
            ElseClauseSyntax? currentElse = null;

            if (_elseBody.Count > 0)
            {
                currentElse = ElseClause(_elseBody.AsBlock());
            }

            // Идем по веткам с конца в начало, вкладывая их друг в друга
            for (int i = _branches.Count - 1; i >= 0; i--)
            {
                var (condition, bodyStatements) = _branches[i];

                var ifNode = IfStatement(condition, bodyStatements.AsBlock());

                // Если это не последняя ветка (индекс с конца), прикрепляем предыдущий собранный хвост
                if (currentElse is not null)
                {
                    ifNode = ifNode.WithElse(currentElse);
                }

                // На следующем шаге цикла этот IF станет частью ELSE для более верхнего IF
                if (i > 0)
                {
                    currentElse = ElseClause(ifNode);
                }
                else
                {
                    // Самый верхний IF возвращаем наружу
                    return ifNode;
                }
            }

            throw new InvalidOperationException("Ошибка сборки AST");
        }
    }
}
