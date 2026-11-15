namespace TeamProject.Collections.Querying.Parsing
{
    internal record FilterToken(FilterTokenType Type, string Value)
    {
        public override string ToString() => $"{Type}({Value})";
    }
}
