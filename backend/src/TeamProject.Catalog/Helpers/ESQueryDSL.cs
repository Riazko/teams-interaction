namespace TeamProject.Catalog.Helpers
{
    internal class ESQueryDSL
    {
        public const string QUERY = "query";

        public const string BOOL = "bool";

        public const string EXISTS = "exists";

        public const string RANGE = "range";

        public const string VALUE = "value";

        public const string TERM = "term";
        public const string TERMS = "terms";

        public const string FIELD = "field";
        public const string FIELDS = "fields";

        public const string FILTER = "filter";

        public const string MULTI_MATCH = "multi_match";

        public const string MUST = "must";
        public const string MUST_NOT = "must_not";

        public const string SHOULD = "should";
        public const string MINIMUM_SHOULD_MATCH = "minimum_should_match";

        public const string SORT = "sort";

        public const string GT = "gt";
        public const string GTE = "gte";
        public const string LT = "lt";
        public const string LTE = "lte";

        public const string ORDER = "order";
        public const string ORDER_ASC = "asc";
        public const string ORDER_DESC = "desc";

        public const string FUZZINESS = "fuzziness";
        public const string OPERATOR = "operator";
        public const string OPERATOR_AND = "and";
    }
}
