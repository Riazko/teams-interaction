namespace TeamProject.Collections.Querying.Parsing
{
    internal enum FilterTokenType
    {
        Identifier,
        Value,
        Null,
        Eq,
        Ne,
        Gt,
        Ge,
        Lt,
        Le,
        In,
        And,
        Or,
        LParen,
        RParen,
        Comma,
    }
}
