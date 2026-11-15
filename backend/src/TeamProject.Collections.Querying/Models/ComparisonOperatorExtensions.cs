namespace TeamProject.Collections.Querying.Models
{
    public static class ComparisonOperatorExtensions
    {
        public static string ToHumanReadableString(this ComparisonOperator comparisonOperator)
        {
            return comparisonOperator switch
            {
                ComparisonOperator.Equal => "==",
                ComparisonOperator.NotEqual => "!=",
                ComparisonOperator.GreaterThan => ">",
                ComparisonOperator.GreaterThanOrEqual => ">=",
                ComparisonOperator.LessThan => "<",
                ComparisonOperator.LessThanOrEqual => "<=",
                ComparisonOperator.In => "IN",
                _ => throw new NotImplementedException("Неизвестный оператор сравнения"),
            };
        }
    }
}
