using System.Text.Json;

namespace ElasticSearchDSL
{
    /// <summary>
    /// Конструктор поисковых запросов к Elastic Search
    /// </summary>
    public class ESQueryBuilder
    {
        private readonly JsonObject root = [];
        private readonly JsonObject queryNode = [];

        public ESQueryBuilder()
        {
            root["query"] = queryNode;
        }

        #region Публичные интерфейсы (Контракты)

        public interface IBoolScope
        {
            IFilterScope Filter();
            IMustScope Must();
            IMustNotScope MustNot();
            IShouldScope Should();
        }

        public interface IFilterScope
        {
            IFilterScope Term(string field, object value);
            IFilterScope Terms<T>(string field, IEnumerable<T> values);
            IFilterScope Range(string field, string operation, object value);
            IBoolScope Bool();
        }

        public interface IMustScope
        {
            IMustScope Match(string field, string query);
            IMustScope Term(string field, object value);
        }

        public interface IMustNotScope
        {
            IMustNotScope Exists(string field);
        }

        public interface IShouldScope
        {
            IShouldScope MinimumShouldMatch(int count);
            IShouldScope Term(string field, object value);
            IShouldScope Range(string field, string operation, object value);
            IShouldScope Range(string field, IEnumerable<(string Operation, object Value)> ranges);
        }

        #endregion

        #region Стартовые методы корневого билдера

        public IBoolScope Bool()
        {
            var boolNode = new JsonObject();
            queryNode["bool"] = boolNode;
            return new BoolScope(boolNode);
        }

        public ESQueryBuilder Size(int size)
        {
            root["size"] = size;
            return this;
        }

        public ESQueryBuilder From(int from)
        {
            root["from"] = from;
            return this;
        }

        public ESQueryBuilder SearchAfter(params object[] values)
        {
            root["search_after"] = new JsonArray([.. values.Select(v => JsonValue.Create(v))]);
            return this;
        }

        /// <summary>
        /// Сборка в JsonObject
        /// </summary>
        public JsonObject Build() => root;

        /// <summary>
        /// Сборка в JSON-строку
        /// </summary>
        public string BuildJsonString(bool writeIndented = false)
        {
            return root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = writeIndented
            });
        }

        #endregion

        #region Внутренняя реализация Scope-классов (Инкапсуляция)

        private class BoolScope(JsonObject boolNode) : IBoolScope
        {
            public IFilterScope Filter()
            {
                // Если блок filter уже создавался, используем его, иначе создаем новый массив
                if (!boolNode.TryGetPropertyValue("filter", out var node) || node is not JsonArray filterArray)
                {
                    filterArray = [];
                    boolNode["filter"] = filterArray;
                }
                return new FilterScope(filterArray);
            }

            public IMustScope Must()
            {
                if (!boolNode.TryGetPropertyValue("must", out var node) || node is not JsonArray mustArray)
                {
                    mustArray = [];
                    boolNode["must"] = mustArray;
                }
                return new MustScope(mustArray);
            }

            public IShouldScope Should()
            {
                if (!boolNode.TryGetPropertyValue("should", out var node) || node is not JsonArray shouldArray)
                {
                    shouldArray = [];
                    boolNode["should"] = shouldArray;
                }
                return new ShouldScope(boolNode, shouldArray);
            }

            public IMustNotScope MustNot()
            {
                var mustNotNode = new JsonObject();
                boolNode["must_not"] = mustNotNode;

                return new MustNotScope(mustNotNode);
            }
        }

        private class FilterScope(JsonArray array) : IFilterScope
        {
            public IFilterScope Term(string field, object value)
            {
                array.Add(new JsonObject
                {
                    ["term"] = new JsonObject
                    {
                        [field] = JsonValue.Create(value)
                    }
                });
                return this;
            }

            public IFilterScope Terms<T>(string field, IEnumerable<T> values)
            {
                array.Add(new JsonObject
                {
                    ["terms"] = new JsonObject
                    {
                        [field] = new JsonArray([.. values.Select(v => JsonValue.Create(v))])
                    }
                });
                return this;
            }

            public IFilterScope Range(string field, string operation, object value)
            {
                array.Add(new JsonObject
                {
                    ["range"] = new JsonObject
                    {
                        [field] = new JsonObject
                        {
                            [operation] = JsonValue.Create(value)
                        }
                    }
                });
                return this;
            }

            public IBoolScope Bool()
            {
                var boolNode = new JsonObject();

                array.Add(new JsonObject
                {
                    ["bool"] = boolNode
                });
                return new BoolScope(boolNode);
            }
        }

        private class MustScope(JsonArray array) : IMustScope
        {
            public IMustScope Match(string field, string query)
            {
                array.Add(new JsonObject
                {
                    ["match"] = new JsonObject
                    {
                        [field] = query
                    }
                });
                return this;
            }

            public IMustScope Term(string field, object value)
            {
                array.Add(new JsonObject
                {
                    ["term"] = new JsonObject
                    {
                        [field] = JsonValue.Create(value)
                    }
                });
                return this;
            }
        }

        private class MustNotScope(JsonObject mustNotNode) : IMustNotScope
        {
            public IMustNotScope Exists(string field)
            {
                mustNotNode["field"] = JsonValue.Create(field);
                return this;
            }
        }

        private class ShouldScope(JsonObject boolNode, JsonArray array) : IShouldScope
        {
            public IShouldScope MinimumShouldMatch(int count)
            {
                // Этот параметр пишется на уровне самого bool, а не внутри массива should
                boolNode["minimum_should_match"] = count;
                return this;
            }

            public IShouldScope Term(string field, object value)
            {
                array.Add(new JsonObject
                {
                    ["term"] = new JsonObject
                    {
                        [field] = JsonValue.Create(value)
                    }
                });
                return this;
            }

            public IShouldScope Range(string field, string operation, object value)
            {
                array.Add(new JsonObject
                {
                    ["range"] = new JsonObject
                    {
                        [field] = new JsonObject
                        {
                            [operation] = JsonValue.Create(value)
                        }
                    }
                });
                return this;
            }

            public IShouldScope Range(string field, IEnumerable<(string Operation, object Value)> ranges)
            {
                var fieldRanges = new JsonObject();

                foreach (var (Operation, Value) in ranges)
                {
                    fieldRanges.Add(Operation, JsonValue.Create(Value));
                }

                array.Add(new JsonObject
                {
                    ["range"] = new JsonObject
                    {
                        [field] = fieldRanges
                    }
                });
                return this;
            }
        }

        #endregion
    }
}
