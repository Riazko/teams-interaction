using JsonWriterExtensions;
using System.Text;
using System.Text.Json;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Contract.Queries.Enums;
using TeamProject.Catalog.Helpers;

namespace TeamProject.Catalog.Serializers
{
    internal class GetCatalogQuerySerializer(GetCatalogQuery query)
    {
        public string Serialize()
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            using (writer.WriteObject())
            {
                using (writer.WriteObject(ESQueryDSL.QUERY))
                {
                    using (writer.WriteObject(ESQueryDSL.BOOL))
                    {
                        using (writer.WriteArray(ESQueryDSL.FILTER))
                        {
                            WriteCheckAccessFilter(writer);
                            WriteEduYearFilter(writer);
                            WriteEduTermFilter(writer);
                            WriteOnlyWithStudentsFilter(writer);
                            WriteProjectInstanceStatusFilter(writer);
                            WriteNumberOfIterationsFilter(writer);
                            WriteNumberOfStudentsFilter(writer);
                            WriteCuratorFilters(writer);
                            WriteProgramIdsFilter(writer);
                        }
                        WriteSearchQuery(writer);
                    }
                }
                WriteSorting(writer);

                if (query.Pagination is not null)
                {
                    writer.WriteNumber("from", query.Pagination.PageSize * (query.Pagination.PageNumber - 1));
                    writer.WriteNumber("size", query.Pagination.PageSize);
                }
            }

            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private void WriteCheckAccessFilter(Utf8JsonWriter writer)
        {
            if (query.OnlyForUserId is not null)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.TERM))
                    {
                        using (writer.WriteObject(CatalogItemFieldName.USER_GUIDS))
                        {
                            writer.WriteString(ESQueryDSL.VALUE, query.OnlyForUserId.Value);
                        }
                    }
                }
            }
        }

        private void WriteEduYearFilter(Utf8JsonWriter writer)
        {
            using (writer.WriteObject())
            {
                using (writer.WriteObject(ESQueryDSL.TERM))
                {
                    using (writer.WriteObject(CatalogItemFieldName.EDU_YEAR))
                    {
                        writer.WriteNumber(ESQueryDSL.VALUE, query.EduPeriod.Year.GetValue());
                    }
                }
            }
        }

        private void WriteEduTermFilter(Utf8JsonWriter writer)
        {
            using (writer.WriteObject())
            {
                using (writer.WriteObject(ESQueryDSL.TERM))
                {
                    using (writer.WriteObject(CatalogItemFieldName.EDU_TERM))
                    {
                        writer.WriteNumber(ESQueryDSL.VALUE, query.EduPeriod.Term.GetValue());
                    }
                }
            }
        }

        private static void WriteOnlyWithStudentsFilter(Utf8JsonWriter writer)
        {
            using (writer.WriteObject())
            {
                using (writer.WriteObject(ESQueryDSL.RANGE))
                {
                    using (writer.WriteObject(CatalogItemFieldName.NUMBER_OF_STUDENTS))
                    {
                        writer.WriteNumber(ESQueryDSL.GT, 0);
                    }
                }
            }
        }

        private void WriteProjectInstanceStatusFilter(Utf8JsonWriter writer)
        {
            if (query.ProjectInstanceStatus == ProjectInstanceStatusFilter.Active)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.TERM))
                    {
                        using (writer.WriteObject(CatalogItemFieldName.IS_ACTIVE))
                        {
                            writer.WriteBoolean(ESQueryDSL.VALUE, true);
                        }
                    }
                }
            }
            else if (query.ProjectInstanceStatus == ProjectInstanceStatusFilter.Closed)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.TERM))
                    {
                        using (writer.WriteObject(CatalogItemFieldName.IS_ACTIVE))
                        {
                            writer.WriteBoolean(ESQueryDSL.VALUE, false);
                        }
                    }
                }
            }
        }

        private void WriteNumberOfIterationsFilter(Utf8JsonWriter writer)
        {
            if (query.NumberOfIterations.HasValue && query.NumberOfIterations.Value != 0)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.BOOL))
                    {
                        using (writer.WriteArray(ESQueryDSL.SHOULD))
                        {
                            if (query.NumberOfIterations.Value.HasFlag(NumberOfIterationsFilter.Zero))
                            {
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject(ESQueryDSL.TERM))
                                    {
                                        using (writer.WriteObject(CatalogItemFieldName.NUMBER_OF_ITERATIONS))
                                        {
                                            writer.WriteNumber(ESQueryDSL.VALUE, 0);
                                        }
                                    }
                                }
                            }

                            if (query.NumberOfIterations.Value.HasFlag(NumberOfIterationsFilter.One))
                            {
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject(ESQueryDSL.TERM))
                                    {
                                        using (writer.WriteObject(CatalogItemFieldName.NUMBER_OF_ITERATIONS))
                                        {
                                            writer.WriteNumber(ESQueryDSL.VALUE, 1);
                                        }
                                    }
                                }
                            }

                            if (query.NumberOfIterations.Value.HasFlag(NumberOfIterationsFilter.Two))
                            {
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject(ESQueryDSL.TERM))
                                    {
                                        using (writer.WriteObject(CatalogItemFieldName.NUMBER_OF_ITERATIONS))
                                        {
                                            writer.WriteNumber(ESQueryDSL.VALUE, 2);
                                        }
                                    }
                                }
                            }

                            if (query.NumberOfIterations.Value.HasFlag(NumberOfIterationsFilter.ThreeAndMore))
                            {
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject(ESQueryDSL.RANGE))
                                    {
                                        using (writer.WriteObject(CatalogItemFieldName.NUMBER_OF_ITERATIONS))
                                        {
                                            writer.WriteNumber(ESQueryDSL.GTE, 3);
                                        }
                                    }
                                }
                            }
                        }
                        writer.WriteNumber(ESQueryDSL.MINIMUM_SHOULD_MATCH, 1);
                    }
                }
            }
        }

        private void WriteNumberOfStudentsFilter(Utf8JsonWriter writer)
        {
            if (query.NumberOfStudents.HasValue && query.NumberOfStudents.Value != 0)
            {
                writer.WriteStartObject();
                writer.WriteStartObject(ESQueryDSL.BOOL);
                writer.WriteNumber(ESQueryDSL.MINIMUM_SHOULD_MATCH, 1);
                writer.WriteStartArray(ESQueryDSL.SHOULD);

                if (query.NumberOfStudents.Value.HasFlag(NumberOfStudentsFilter.One))
                {
                    writer.WriteStartObject();
                    writer.WriteStartObject(ESQueryDSL.TERM);
                    writer.WriteStartObject(CatalogItemFieldName.NUMBER_OF_STUDENTS);
                    writer.WriteNumber(ESQueryDSL.VALUE, 1);
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                }

                if (query.NumberOfStudents.Value.HasFlag(NumberOfStudentsFilter.Two))
                {
                    writer.WriteStartObject();
                    writer.WriteStartObject(ESQueryDSL.TERM);
                    writer.WriteStartObject(CatalogItemFieldName.NUMBER_OF_STUDENTS);
                    writer.WriteNumber(ESQueryDSL.VALUE, 2);
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                }

                if (query.NumberOfStudents.Value.HasFlag(NumberOfStudentsFilter.ThreeToSeven))
                {
                    writer.WriteStartObject();
                    writer.WriteStartObject(ESQueryDSL.RANGE);
                    writer.WriteStartObject(CatalogItemFieldName.NUMBER_OF_STUDENTS);
                    writer.WriteNumber(ESQueryDSL.GTE, 3);
                    writer.WriteNumber(ESQueryDSL.LTE, 7);
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                }

                if (query.NumberOfStudents.Value.HasFlag(NumberOfStudentsFilter.EightAndMore))
                {
                    writer.WriteStartObject();
                    writer.WriteStartObject(ESQueryDSL.RANGE);
                    writer.WriteStartObject(CatalogItemFieldName.NUMBER_OF_STUDENTS);
                    writer.WriteNumber(ESQueryDSL.GTE, 8);
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject(); // bool
                writer.WriteEndObject(); // объект с описанием фильтра по количеству студентов
            }
        }

        private void WriteCuratorFilters(Utf8JsonWriter writer)
        {
            if (query.OnlyWithExternalCurator)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.TERM))
                    {
                        using (writer.WriteObject($"{CatalogItemFieldName.MAIN_CURATOR}.{CatalogItemFieldName.CURATOR_IS_EXTERNAL}"))
                        {
                            writer.WriteBoolean(ESQueryDSL.VALUE, true);
                        }
                    }
                }
            }

            if (query.OnlyWithoutCurator)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.BOOL))
                    {
                        using (writer.WriteObject(ESQueryDSL.MUST_NOT))
                        {
                            using (writer.WriteObject(ESQueryDSL.EXISTS))
                            {
                                writer.WriteString(ESQueryDSL.FIELD, CatalogItemFieldName.MAIN_CURATOR);
                            }
                        }
                    }
                }
            }

            if (query.CuratorFullName is not null)
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.BOOL))
                    {
                        writer.WriteNumber(ESQueryDSL.MINIMUM_SHOULD_MATCH, 1);
                        using (writer.WriteArray(ESQueryDSL.SHOULD))
                        {
                            using (writer.WriteObject())
                            {
                                using (writer.WriteObject(ESQueryDSL.TERM))
                                {
                                    using (writer.WriteObject($"{CatalogItemFieldName.MAIN_CURATOR}.{CatalogItemFieldName.PERSON_NAME}.keyword"))
                                    {
                                        writer.WriteString(ESQueryDSL.VALUE, query.CuratorFullName);
                                    }
                                }
                            }
                            using (writer.WriteObject())
                            {
                                using (writer.WriteObject(ESQueryDSL.TERM))
                                {
                                    using (writer.WriteObject($"{CatalogItemFieldName.ADDITIONAL_CURATORS}.{CatalogItemFieldName.PERSON_NAME}.keyword"))
                                    {
                                        writer.WriteString(ESQueryDSL.VALUE, query.CuratorFullName);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void WriteProgramIdsFilter(Utf8JsonWriter writer)
        {
            if (query.ProgramIds.Any())
            {
                using (writer.WriteObject())
                {
                    using (writer.WriteObject(ESQueryDSL.TERMS))
                    {
                        using (writer.WriteArray(CatalogItemFieldName.PROGRAM_IDS))
                        {
                            foreach (var programId in query.ProgramIds)
                            {
                                writer.WriteNumberValue(programId.Value);
                            }
                        }
                    }
                }
            }
        }

        private void WriteSearchQuery(Utf8JsonWriter writer)
        {
            if (!string.IsNullOrWhiteSpace(query.SearchQuery))
            {
                using (writer.WriteObject(ESQueryDSL.MUST))
                {
                    using (writer.WriteObject(ESQueryDSL.MULTI_MATCH))
                    {
                        using (writer.WriteArray(ESQueryDSL.FIELDS))
                        {
                            writer.WriteStringValue(CatalogItemFieldName.TITLE);
                            writer.WriteStringValue(CatalogItemFieldName.SHORT_TITLES);
                            writer.WriteStringValue(CatalogItemFieldName.TITLES_FOR_DIPLOMA);
                            writer.WriteStringValue(CatalogItemFieldName.DESCRIPTION);
                            writer.WriteStringValue(CatalogItemFieldName.PASSPORT_NUMBER);
                            writer.WriteStringValue($"{CatalogItemFieldName.MAIN_CURATOR}.{CatalogItemFieldName.PERSON_NAME}");
                            writer.WriteStringValue($"{CatalogItemFieldName.STUDENTS}.{CatalogItemFieldName.PERSON_NAME}");
                        }
                        writer.WriteNumber(ESQueryDSL.FUZZINESS, 0);
                        writer.WriteString(ESQueryDSL.OPERATOR, ESQueryDSL.OPERATOR_AND);
                        writer.WriteString(ESQueryDSL.QUERY, query.SearchQuery);
                    }
                }
            }
        }

        private void WriteSorting(Utf8JsonWriter writer)
        {
            if (query.OrderBy.Any())
            {
                using (writer.WriteArray(ESQueryDSL.SORT))
                {
                    foreach (var orderByField in query.OrderBy)
                    {
                        using (writer.WriteObject())
                        {
                            using (writer.WriteObject(CatalogItemFieldName.MapName(orderByField.Field)))
                            {
                                writer.WriteString(ESQueryDSL.ORDER, orderByField.IsDescending ? ESQueryDSL.ORDER_DESC : ESQueryDSL.ORDER_ASC);
                            }
                        }
                    }

                    //using (writer.WriteObject())
                    //{
                    //    using (writer.WriteObject($"{CatalogItemFieldName.TITLE}.keyword"))
                    //    {
                    //        writer.WriteString(ESQueryDSL.ORDER, ESQueryDSL.ORDER_ASC);
                    //    }
                    //}
                    //using (writer.WriteObject())
                    //{
                    //    using (writer.WriteObject(CatalogItemFieldName.INSTANCE_NUMBER))
                    //    {
                    //        writer.WriteString(ESQueryDSL.ORDER, ESQueryDSL.ORDER_ASC);
                    //    }
                    //}
                }
            }
        }
    }
}
