using JsonWriterExtensions;
using System.Text;
using System.Text.Json;
using TeamProject.Collections.Querying.Abstractions;
using TeamProject.Collections.Querying.Models;

namespace TeamProject.Catalog.Serializers
{
    internal class CatalogQuerySerializer
    {
        public static string BuildSearchBody(IFilterNode filterRoot, int skip, int top)
        {
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true })) // Включим отступы для красоты
            {
                writer.WriteStartObject();
                writer.WriteNumber("from", skip);
                writer.WriteNumber("size", top);

                writer.WriteStartObject("query");
                writer.WriteStartObject("bool");

                if (filterRoot != null)
                {
                    writer.WriteStartArray("filter");
                    WriteFilterNode(writer, filterRoot);
                    writer.WriteEndArray();
                }

                writer.WriteEndObject(); // bool
                writer.WriteEndObject(); // query
                writer.WriteEndObject(); // root
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private static void WriteFilterNode(Utf8JsonWriter writer, IFilterNode node)
        {
            if (node is LogicalNode logical)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject("bool"))
                    {
                        using (writer.WriteArray(logical.Operator == LogicalOperator.And ? "filter" : "should"))
                        {
                            foreach (var operand in logical.Operands)
                            {
                                WriteFilterNode(writer, operand);
                            }
                        }
                    }
                }
            }
            else if (node is ComparisonNode comparison)
            {
                using (writer.WriteObject())
                {
                    switch (comparison.Operator)
                    {
                        case ComparisonOperator.Equal:
                            using (writer.WriteObject("term"))
                            {
                                WritePropertyWithValue(writer, comparison.Field, comparison.Value);
                            }
                            break;
                        case ComparisonOperator.NotEqual:
                            using (writer.WriteObject("bool"))
                            {
                                using (writer.WriteArray("must_not"))
                                {
                                    using (writer.WriteObject())
                                    {
                                        using (writer.WriteObject("term"))
                                        {
                                            WritePropertyWithValue(writer, comparison.Field, comparison.Value);
                                        }
                                    }
                                }
                            }
                            break;
                        case ComparisonOperator.GreaterThan:
                        case ComparisonOperator.GreaterThanOrEqual:
                        case ComparisonOperator.LessThan:
                        case ComparisonOperator.LessThanOrEqual:
                            using (writer.WriteObject("range"))
                            {
                                using (writer.WriteObject(comparison.Field))
                                {
                                    WritePropertyWithValue(writer, MapComparisonOperator(comparison.Operator), comparison.Value);
                                }
                            }
                            break;
                    }
                }
            }
        }

        private static string MapComparisonOperator(ComparisonOperator op)
        {
            return op switch
            {
                ComparisonOperator.GreaterThan => "gt",
                ComparisonOperator.GreaterThanOrEqual => "gte",
                ComparisonOperator.LessThan => "lt",
                ComparisonOperator.LessThanOrEqual => "lte",
                _ => throw new NotSupportedException()
            };
        }

        private static void WritePropertyWithValue(Utf8JsonWriter writer, string propertyName, object? value)
        {
            if (value is null)
            {
                writer.WriteNull(propertyName);
                return;
            }

            switch (value)
            {
                case int intVal:
                    writer.WriteNumber(propertyName, intVal);
                    break;
                case long longVal:
                    writer.WriteNumber(propertyName, longVal);
                    break;
                case double doubleVal:
                    writer.WriteNumber(propertyName, doubleVal);
                    break;
                case decimal decimalVal:
                    writer.WriteNumber(propertyName, decimalVal);
                    break;
                case bool boolVal:
                    writer.WriteBoolean(propertyName, boolVal);
                    break;
                case DateTime dateTimeVal:
                    writer.WriteString(propertyName, dateTimeVal.ToString("o"));
                    break;
                case Guid guidVal:
                    writer.WriteString(propertyName, guidVal.ToString());
                    break;
                case string stringVal:
                    // Если в объекте все же пришла строка, но внутри нее число, можно оставить запасной вариант с TryParse, либо писать как чистую строку:
                    if (int.TryParse(stringVal, out int parsedInt))
                    {
                        writer.WriteNumber(propertyName, parsedInt);
                    }
                    else if (bool.TryParse(stringVal, out bool parsedBool))
                    {
                        writer.WriteBoolean(propertyName, parsedBool);
                    }
                    else
                    {
                        writer.WriteString(propertyName, stringVal);
                    }
                    break;
                default:
                    // На крайний случай приводим к строке
                    writer.WriteString(propertyName, value.ToString());
                    break;
            }
        }
    }
}
