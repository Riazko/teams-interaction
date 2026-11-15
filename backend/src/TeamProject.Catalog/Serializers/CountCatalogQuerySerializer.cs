using JsonWriterExtensions;
using System.Text;
using System.Text.Json;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Helpers;

namespace TeamProject.Catalog.Serializers
{
    internal class CountCatalogQuerySerializer(CountCatalogQuery query)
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
                        }
                    }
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
    }
}
