using System.Collections;
using TeamProject.Collections.Querying.Abstractions;

namespace TeamProject.Collections.Querying.Models
{
    public record ComparisonNode(string Field, ComparisonOperator Operator, object? Value) : IFilterNode
    {
        public override string ToString()
        {
            var opStr = Operator.ToHumanReadableString();

            if (Operator == ComparisonOperator.In && Value is IEnumerable collection && Value is not string)
            {
                var elements = collection
                    .Cast<object>()
                    .Select(FormatValue);

                return $"{Field} {opStr} ({string.Join(", ", elements)})";
            }

            return $"{Field} {opStr} {FormatValue(Value)}";
        }

        /// <summary>
        /// Форматирование значений в строке отладки
        /// </summary>
        private static string FormatValue(object? val)
        {
            return val switch
            {
                null => "null",
                bool b => b.ToString().ToLower(),
                short or int or long or float or double or decimal => val.ToString()!,
                _ => $"'{val}'"
            };
        }
    }
}
