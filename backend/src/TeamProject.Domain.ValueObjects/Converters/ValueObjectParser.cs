using System.Diagnostics.CodeAnalysis;

namespace TeamProject.Domain.ValueObjects.Converters
{
    internal static class ValueObjectParser
    {
        public static bool TryParse<TSelf, TInner>(string? input, [NotNullWhen(true)] out TSelf? result)
            where TSelf : IValueObject<TSelf, TInner>
            where TInner : IParsable<TInner> // Ограничение: внутренний тип должен уметь парситься сам
        {
            result = default;

            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            if (TInner.TryParse(input, null, out var parsedInner))
            {
                try
                {
                    result = TSelf.Create(parsedInner);
                    return true;
                }
                catch (ArgumentException)
                {
                    return false;
                }
            }

            return false;
        }

        public static bool TryParseString<TSelf>(string? input, [NotNullWhen(true)] out TSelf? result)
            where TSelf : IValueObject<TSelf, string>
        {
            result = default;

            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            try
            {
                result = TSelf.Create(input);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
