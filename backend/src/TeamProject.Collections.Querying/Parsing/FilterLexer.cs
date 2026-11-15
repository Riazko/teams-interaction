using System.Text.RegularExpressions;

namespace TeamProject.Collections.Querying.Parsing
{
    internal static partial class FilterLexer
    {
        public static List<FilterToken> Tokenize(string input)
        {
            var tokens = new List<FilterToken>();
            int i = 0;

            while (i < input.Length)
            {
                char ch = input[i];

                if (char.IsWhiteSpace(ch))
                {
                    i++;
                    continue;
                }

                if (ch == '(')
                {
                    tokens.Add(new FilterToken(FilterTokenType.LParen, "("));
                    i++;
                    continue;
                }

                if (ch == ')')
                {
                    tokens.Add(new FilterToken(FilterTokenType.RParen, ")"));
                    i++;
                    continue;
                }

                // Обработка запятой (для оператора IN)
                if (ch == ',')
                {
                    tokens.Add(new FilterToken(FilterTokenType.Comma, ","));
                    i++;
                    continue;
                }

                // Обработка строковых значений в одинарных кавычках
                if (ch == '\'')
                {
                    tokens.Add(ReadStringLiteral(input, ref i));
                    continue;
                }

                // Считываем слово или число целиком
                if (char.IsLetterOrDigit(ch) || ch == '_' || ch == '-')
                {
                    tokens.Add(ReadWordOrNumber(input, ref i));
                    continue;
                }

                throw new ArgumentException($"Неизвестный символ в запросе: {ch}");
            }
            return tokens;
        }

        private static FilterToken ReadStringLiteral(string input, ref int index)
        {
            int start = ++index; // Пропускаем открывающую кавычку
            while (index < input.Length && input[index] != '\'')
            {
                index++;
            }

            if (index >= input.Length)
            {
                throw new ArgumentException("Синтаксическая ошибка: незакрытая кавычка.");
            }

            string val = input[start..index];
            index++; // Пропускаем закрывающую кавычку
            return new FilterToken(FilterTokenType.Value, val);
        }

        private static FilterToken ReadWordOrNumber(string input, ref int index)
        {
            int start = index;
            while (index < input.Length && (char.IsLetterOrDigit(input[index]) || input[index] == '_' || input[index] == '.' || input[index] == '-'))
            {
                index++;
            }
            string word = input[start..index];

            if (Keywords.TryGetValue(word, out FilterTokenType matchedType))
            {
                return new FilterToken(matchedType, word);
            }

            if (IsNumberRegex.IsMatch(word))
            {
                return new FilterToken(FilterTokenType.Value, word);
            }

            return new FilterToken(FilterTokenType.Identifier, word);
        }

        private static readonly Dictionary<string, FilterTokenType> Keywords = new(StringComparer.OrdinalIgnoreCase)
        {
            { "null", FilterTokenType.Null },
            { "and",  FilterTokenType.And },
            { "or",   FilterTokenType.Or },
            { "eq",   FilterTokenType.Eq },
            { "ne",   FilterTokenType.Ne },
            { "gt",   FilterTokenType.Gt },
            { "ge",   FilterTokenType.Ge },
            { "lt",   FilterTokenType.Lt },
            { "le",   FilterTokenType.Le },
            { "in",   FilterTokenType.In },
        };

        /// <summary>
        /// Регулярное выражение для проверки чисел:
        /// </summary>
        /// <remarks>
        /// ^-? - опциональный минус в начале
        /// \d+ - одна или более цифр
        /// (\.\d+)? - опциональная точка и цифры после нее (для дробных чисел)
        /// </remarks>
        private static readonly Regex IsNumberRegex = IsNumberGeneratedRegex();

        [GeneratedRegex(@"^-?\d+(\.\d+)?$", RegexOptions.Compiled)]
        private static partial Regex IsNumberGeneratedRegex();
    }
}
