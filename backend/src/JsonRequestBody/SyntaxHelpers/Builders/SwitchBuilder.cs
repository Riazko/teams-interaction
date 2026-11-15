using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Builders
{
    internal class SwitchBuilder
    {
        private readonly ExpressionSyntax _expression;
        private readonly List<SwitchSectionSyntax> _sections = new();

        /// <summary>
        /// Закрытый конструктор, принимает выражение для switch(...)
        /// </summary>
        private SwitchBuilder(ExpressionSyntax expression)
        {
            _expression = expression;
        }

        /// <summary>
        /// Точка входа: <code>SwitchBuilder.Switch(IdentifierName("valueKind"))</code>
        /// </summary>
        public static SwitchBuilder Switch(ExpressionSyntax expression)
        {
            return new SwitchBuilder(expression);
        }

        /// <summary>
        /// Добавить case
        /// </summary>
        public SwitchBuilder Case(ExpressionSyntax caseExpression, params StatementSyntax[] statements)
        {
            var label = CaseSwitchLabel(caseExpression);

            var statementList = new List<StatementSyntax>(statements)
            {
                BreakStatement() // обязательно добавляем break; в конец
            };

            var section = SwitchSection(
                List<SwitchLabelSyntax>([label]),
                List(statementList)
            );

            _sections.Add(section);
            return this;
        }

        /// <summary>
        /// Добавить ветку default
        /// </summary>
        public SwitchStatementSyntax Default(params StatementSyntax[] statements)
        {
            var label = DefaultSwitchLabel();
            var statementList = new List<StatementSyntax>(statements)
            {
                BreakStatement()
            };

            var section = SwitchSection(
                List<SwitchLabelSyntax>([label]),
                List(statementList)
            );

            _sections.Add(section);
            return Build();
        }

        /// <summary>
        /// Собрать конструкцию
        /// </summary>
        public SwitchStatementSyntax Build()
        {
            return SwitchStatement(_expression, List(_sections));
        }
    }
}
