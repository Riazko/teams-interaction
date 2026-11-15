using TeamProject.Collections.Querying.Abstractions;
using TeamProject.Collections.Querying.Models;

namespace TeamProject.Collections.Querying.Parsing
{
    public class FilterParser
    {
        public static IFilterNode Parse(string value)
        {
            var tokens = FilterLexer.Tokenize(value);
            var ctx = new TokenStreamReader(tokens);

            return ParseRoot(ctx);
        }

        /// <summary>
        /// Выделенный корневой метод. Его же вызываем рекурсивно для обработки скобок
        /// </summary>
        private static IFilterNode ParseRoot(TokenStreamReader ctx)
        {
            // Задаем иерархию приоритетов прямо здесь с помощью лямбда-выражений:
            // Скобки/Сравнения (Primary) -> собираются в цепочки AND -> собираются в цепочки OR

            return ParseLogicalChain(ctx,
                parseHigherPriority: () => ParseLogicalChain(ctx,
                    parseHigherPriority: () => ParsePrimaryExpression(ctx),
                    targetTokenType: FilterTokenType.And,
                    logicalOp: LogicalOperator.And
                ),
                targetTokenType: FilterTokenType.Or,
                logicalOp: LogicalOperator.Or
            );
        }

        /// <summary>
        /// Универсальный метод для сборки плоских цепочек AND и OR
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="parseHigherPriority"></param>
        /// <param name="targetTokenType"></param>
        /// <param name="logicalOp"></param>
        /// <returns></returns>
        private static IFilterNode ParseLogicalChain(TokenStreamReader reader, Func<IFilterNode> parseHigherPriority, FilterTokenType targetTokenType, LogicalOperator logicalOp)
        {
            var node = parseHigherPriority();

            if (reader.TryReadExpected(targetTokenType))
            {
                var logicalNode = new LogicalNode(logicalOp);
                logicalNode.AddOperand(node);

                do
                {
                    logicalNode.AddOperand(parseHigherPriority());
                }
                while (reader.TryReadExpected(targetTokenType));

                return logicalNode;
            }
            return node;
        }

        /// <summary>
        /// Обработка скобок или атомарного сравнения полей
        /// </summary>
        private static IFilterNode ParsePrimaryExpression(TokenStreamReader reader)
        {
            if (reader.TryReadExpected(FilterTokenType.LParen))
            {
                var node = ParseRoot(reader); // Рекурсивно уходим парсить всё, что внутри скобок
                reader.ReadRequired(FilterTokenType.RParen, "Ожидалась закрывающая скобка");
                return node;
            }

            var fieldToken = reader.ReadRequired(FilterTokenType.Identifier, "Ожидалось имя поля");
            var operatorToken = reader.Read();

            if (operatorToken.Type == FilterTokenType.In)
            {
                reader.ReadRequired(FilterTokenType.LParen, "Ожидалась открывающая скобка после оператора IN");

                var valuesList = new List<object>();

                // Считываем список значений через запятую
                do
                {
                    var valToken = reader.ReadRequired(FilterTokenType.Value, "Ожидалось значение в списке IN");

                    var typedValue = ParseTypedValue(valToken.Value);

                    valuesList.Add(typedValue);
                }
                while (reader.TryReadExpected(FilterTokenType.Comma));

                reader.ReadRequired(FilterTokenType.RParen, "Ожидалась закрывающая скобка после списка значений IN");

                return new ComparisonNode(fieldToken.Value, ComparisonOperator.In, valuesList); // Сохраняем как список объектов
            }

            if (operatorToken.Type == FilterTokenType.Eq || operatorToken.Type == FilterTokenType.Ne || operatorToken.Type == FilterTokenType.Gt || operatorToken.Type == FilterTokenType.Ge || operatorToken.Type == FilterTokenType.Lt || operatorToken.Type == FilterTokenType.Le)
            {
                var valueToken = reader.Read();

                if (valueToken.Type == FilterTokenType.Null)
                {
                    if (operatorToken.Type == FilterTokenType.Eq || operatorToken.Type == FilterTokenType.Ne)
                    {
                        return new ComparisonNode(fieldToken.Value, MapOperator(operatorToken.Type), null);
                    }
                    else
                    {
                        throw new Exception($"Некорректная операция: оператор '{operatorToken.Value}' не может быть использован со значением null. Допускаются только 'eq' и 'ne'.");
                    }
                }
                else if (valueToken.Type == FilterTokenType.Value)
                {
                    return new ComparisonNode(fieldToken.Value, MapOperator(operatorToken.Type), ParseTypedValue(valueToken.Value));
                }
                else
                {
                    throw new Exception($"Ожидалось значение поля или null, но найдено: {valueToken.Value}");
                }
            }

            throw new Exception($"Ожидался оператор сравнения, но найдено: {operatorToken.Value}");
        }

        private static ComparisonOperator MapOperator(FilterTokenType type)
        {
            return type switch
            {
                FilterTokenType.Eq => ComparisonOperator.Equal,
                FilterTokenType.Ne => ComparisonOperator.NotEqual,
                FilterTokenType.Gt => ComparisonOperator.GreaterThan,
                FilterTokenType.Ge => ComparisonOperator.GreaterThanOrEqual,
                FilterTokenType.Lt => ComparisonOperator.LessThan,
                FilterTokenType.Le => ComparisonOperator.LessThanOrEqual,
                _ => throw new ArgumentException("Неверный тип оператора")
            };
        }

        private static object ParseTypedValue(string rawValue)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return rawValue;
            }

            // Проверяем на логический тип
            if (bool.TryParse(rawValue, out bool boolVal))
            {
                return boolVal;
            }

            // Проверяем на целочисленный тип (int)
            if (int.TryParse(rawValue, out int intVal))
            {
                return intVal;
            }

            // Проверяем на длинное целое (long), например для Unix-timestamp или больших ID
            if (long.TryParse(rawValue, out long longVal))
            {
                return longVal;
            }

            // Проверяем на число с плавающей точкой (single)
            if (float.TryParse(rawValue, out var floatVal))
            {
                return floatVal;
            }

            // Проверяем на число с плавающей точкой (double)
            if (double.TryParse(rawValue, out double doubleVal))
            {
                return doubleVal;
            }

            // 5. Проверяем на Guid (стандартный формат с дефисами)
            if (Guid.TryParse(rawValue, out Guid guidVal))
            {
                return guidVal;
            }

            // Если ни один тип не подошел — возвращаем как чистую строку
            return rawValue;
        }

        /// <summary>
        /// Внутренний контейнер состояния, изолированный для каждого вызова метода Parse()
        /// </summary>
        private class TokenStreamReader(List<FilterToken> tokens)
        {
            private int index = 0;

            /// <summary>
            /// Возвращает текущий токен и сдвигает указатель на один шаг вперед.
            /// Если токены закончились, возвращает пустой токен-заглушку.
            /// </summary>
            public FilterToken Read()
            {
                if (index < tokens.Count)
                {
                    return tokens[index++]; // При постфиксном инкременте сначала происходит возврат, а потом изменение переменной index
                }

                return new FilterToken(FilterTokenType.Value, string.Empty);
            }

            /// <summary>
            /// Проверяет, совпадает ли тип следующего токена с ожидаемым.
            /// Если да — извлекает его (продвигает указатель) и возвращает true.
            /// Если нет — оставляет указатель на месте и возвращает false.
            /// </summary>
            public bool TryReadExpected(FilterTokenType expectedType)
            {
                if (index < tokens.Count && tokens[index].Type == expectedType)
                {
                    index++; // Делаем шаг вперед только при успешном совпадении
                    return true;
                }
                return false;
            }

            /// <summary>
            /// Извлекает токен строго определенного типа.
            /// Если тип не совпадает или поток пуст — выбрасывает информативное исключение.
            /// </summary>
            public FilterToken ReadRequired(FilterTokenType expectedType, string error)
            {
                if (index < tokens.Count && tokens[index].Type == expectedType)
                {
                    return tokens[index++];
                }
                else
                {
                    throw new Exception(error);
                }
            }
        }
    }
}
