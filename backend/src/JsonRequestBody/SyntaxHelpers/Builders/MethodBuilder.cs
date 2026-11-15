using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Builders
{
    internal class MethodBuilder
    {
        private TypeSyntax _returnType = PredefinedType(Token(SyntaxKind.VoidKeyword)); // по умолчанию void
        private string _name = "Method";
        private readonly List<SyntaxToken> _modifiers = [];
        private readonly List<ParameterSyntax> _parameters = [];
        private readonly List<StatementSyntax> _bodyStatements = [];

        // Закрытый конструктор, точка входа через Create()
        private MethodBuilder() { }

        public static MethodBuilder Create() => new();

        public MethodBuilder WithModifiers(params SyntaxKind[] modifiers)
        {
            foreach (var modifier in modifiers)
            {
                _modifiers.Add(Token(modifier));
            }
            return this;
        }

        public MethodBuilder WithReturnType(TypeSyntax returnType)
        {
            _returnType = returnType;
            return this;
        }

        public MethodBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        // Позволяет добавлять параметры по одному
        public MethodBuilder AddParameter(ParameterSyntax parameter)
        {
            _parameters.Add(parameter);
            return this;
        }

        // Или списком
        public MethodBuilder WithParameters(IEnumerable<ParameterSyntax> parameters)
        {
            _parameters.AddRange(parameters);
            return this;
        }

        public MethodBuilder AddStatement(StatementSyntax statement)
        {
            if (statement is BlockSyntax block)
            {
                _bodyStatements.AddRange(block.Statements);
            }
            else
            {
                _bodyStatements.Add(statement);
            }
            return this;
        }

        public MethodBuilder WithBody(params StatementSyntax[] bodyParts)
        {
            foreach (var part in bodyParts)
            {
                AddStatement(part); // Используем наш умный метод добавления
            }
            return this;
        }

        public MethodBuilder WithBody(IEnumerable<StatementSyntax> bodyParts)
        {
            foreach (var part in bodyParts)
            {
                AddStatement(part); // Используем наш умный метод добавления
            }
            return this;
        }

        public MethodDeclarationSyntax Build()
        {
            var optimizedStatements = new List<StatementSyntax>();

            foreach (var statement in _bodyStatements)
            {
                if (statement is BlockSyntax nestedBlock)
                {
                    // Если это блок, вытаскиваем из него все внутренние стейтменты
                    optimizedStatements.AddRange(nestedBlock.Statements);
                }
                else
                {
                    // Обычные стейтменты добавляем как есть
                    optimizedStatements.Add(statement);
                }
            }

            var methodBlock = Block(optimizedStatements);

            var parameterList = ParameterList(SeparatedList(_parameters));

            return MethodDeclaration(_returnType, Identifier(_name))
                .WithModifiers(TokenList(_modifiers))
                .WithParameterList(parameterList)
                .WithBody(methodBlock);
        }
    }

}
