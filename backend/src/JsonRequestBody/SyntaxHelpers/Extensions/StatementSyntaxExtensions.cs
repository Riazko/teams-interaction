using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Extensions
{
    internal static class StatementSyntaxExtensions
    {
        /// <summary>
        /// Оборачивает один стейтмент в фигурные скобки: <code>{<br/>  statement;<br/>}</code>
        /// </summary>
        public static BlockSyntax AsBlock(this StatementSyntax statement)
        {
            return Block(statement);
        }

        /// <summary>
        /// Собирает коллекцию стейтментов в один блок: <code>{<br/>  statement1;<br/>  ...<br/>  statementN;<br/>}</code>
        /// </summary>
        public static BlockSyntax AsBlock(this IEnumerable<StatementSyntax> statements)
        {
            return Block(statements);
        }

        /// <summary>
        /// Оборачивает блок или стейтмент в конструкцию try-catch
        /// </summary>
        public static TryStatementSyntax WrapInTryCatch(this StatementSyntax statement, CatchClauseSyntax catchClause)
        {
            var block = statement is BlockSyntax b ? b : Block(statement);

            return TryStatement(block, SingletonList(catchClause), null);
        }

        /// <summary>
        /// Создает блок catch: <code>catch<br/>{<br/>  statement;<br/>}</code>
        /// </summary>
        public static CatchClauseSyntax AsCatch(this StatementSyntax body)
        {
            var block = body is BlockSyntax b ? b : Block(body);
            return CatchClause().WithBlock(block);
        }

        /// <summary>
        /// Создает блок catch с указанием типа исключения и имени переменной: <code>catch (ExceptionType exceptionVarName)<br/>{<br/>  statement;<br/>}</code>
        /// </summary>
        public static CatchClauseSyntax AsCatch(this StatementSyntax body, TypeSyntax exceptionType, string exceptionVarName)
        {
            var block = body is BlockSyntax b ? b : Block(body);
            return CatchClause()
                .WithDeclaration(CatchDeclaration(exceptionType, Identifier(exceptionVarName)))
                .WithBlock(block);
        }
    }
}
