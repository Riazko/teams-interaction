using System.Collections.ObjectModel;
using TeamProject.Collections.Querying.Abstractions;

namespace TeamProject.Collections.Querying.Models
{
    public record LogicalNode(LogicalOperator Operator) : IFilterNode
    {
        private readonly List<IFilterNode> operands = [];

        public ReadOnlyCollection<IFilterNode> Operands => operands.AsReadOnly();

        public void AddOperand(IFilterNode operand)
        {
            operands.Add(operand);
        }

        public override string ToString()
        {
            var op = $" {Operator.ToString().ToUpper()} ";

            return $"({string.Join(op, Operands.Select(o => o.ToString()))})";
        }
    }
}
