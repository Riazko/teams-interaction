using JsonWriterExtensions;
using System.Text;
using System.Text.Json;

namespace TeamProject.Catalog.Serializers
{
    internal class CreateCatalogIndexSerializer
    {
        /// <summary>
        /// Вернуть json запрос для создания индекса каталога
        /// </summary>
        public static string GetQuery()
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            using (writer.WriteObject())
            {
                #region settings

                using (writer.WriteObject("settings"))
                {
                    using (writer.WriteObject("analysis"))
                    {
                        using (writer.WriteObject("filter"))
                        {
                            using (writer.WriteObject("russian_stop"))
                            {
                                writer.WriteString("type", "stop");
                                writer.WriteString("stopwords", "_russian_");
                            }
                            using (writer.WriteObject("russian_stemmer"))
                            {
                                writer.WriteString("type", "stemmer");
                                writer.WriteString("language", "russian");
                            }
                        }
                        using (writer.WriteObject("analyzer"))
                        {
                            using (writer.WriteObject("ru_analyzer"))
                            {
                                writer.WriteString("type", "custom");
                                writer.WriteString("tokenizer", "standard");
                                using (writer.WriteArray("filter"))
                                {
                                    writer.WriteStringValue("lowercase");
                                    writer.WriteStringValue("russian_stop");
                                    writer.WriteStringValue("russian_stemmer");
                                }
                            }
                        }
                    }
                }

                #endregion

                #region mappings

                using (writer.WriteObject("mappings"))
                {
                    using (writer.WriteObject("properties"))
                    {
                        WriteKeywordProperty(writer, "id");
                        WriteBooleanProperty(writer, "isActive");
                        WriteShortProperty(writer, "eduYear");
                        WriteShortProperty(writer, "eduTerm");
                        WriteIntegerProperty(writer, "projectId");
                        WriteIntegerProperty(writer, "instanceNumber");
                        WriteKeywordProperty(writer, "projectKind");
                        WriteKeywordProperty(writer, "passportNumber");
                        WriteTextPropertyWithSearch(writer, "title");
                        WriteTextPropertyWithSearch(writer, "shortTitles");
                        WriteTextPropertyWithSearch(writer, "titlesForDiploma");
                        WriteTextPropertyWithSearch(writer, "description");
                        WriteTextPropertyWithSearch(writer, "customerOrganizationName");
                        WriteKeywordProperty(writer, "customerOrganizationId");
                        WriteIntegerProperty(writer, "programIds");

                        using (writer.WriteObject("mainCurator"))
                        {
                            using (writer.WriteObject("properties"))
                            {
                                WriteKeywordProperty(writer, "userId");
                                WriteTextPropertyWithSearch(writer, "fullname");
                                WriteKeywordProperty(writer, "avatarUrl");
                                WriteBooleanProperty(writer, "isExternal");
                            }
                        }
                        using (writer.WriteObject("additionalCurators"))
                        {
                            using (writer.WriteObject("properties"))
                            {
                                WriteKeywordProperty(writer, "userId");
                                WriteTextPropertyWithSearch(writer, "fullname");
                                WriteKeywordProperty(writer, "avatarUrl");
                            }
                        }
                        using (writer.WriteObject("students"))
                        {
                            using (writer.WriteObject("properties"))
                            {
                                WriteKeywordProperty(writer, "userId");
                                WriteTextPropertyWithSearch(writer, "fullname");
                                WriteKeywordProperty(writer, "avatarUrl");
                                WriteKeywordProperty(writer, "role");
                            }
                        }
                        WriteIntegerProperty(writer, "numberOfIterations");
                        WriteIntegerProperty(writer, "numberOfStudents");
                        WriteKeywordProperty(writer, "userIds");
                    }
                }
            }

            #endregion

            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        #region helpers

        private static void WriteBooleanProperty(Utf8JsonWriter writer, string propertyName)
        {
            using (writer.WriteObject(propertyName))
            {
                writer.WriteString("type", "boolean");
            }
        }

        private static void WriteShortProperty(Utf8JsonWriter writer, string propertyName)
        {
            using (writer.WriteObject(propertyName))
            {
                writer.WriteString("type", "short");
            }
        }

        private static void WriteIntegerProperty(Utf8JsonWriter writer, string propertyName)
        {
            using (writer.WriteObject(propertyName))
            {
                writer.WriteString("type", "integer");
            }
        }

        private static void WriteKeywordProperty(Utf8JsonWriter writer, string propertyName)
        {
            using (writer.WriteObject(propertyName))
            {
                writer.WriteString("type", "keyword");
            }
        }

        private static void WriteTextProperty(Utf8JsonWriter writer, string propertyName)
        {
            using (writer.WriteObject(propertyName))
            {
                writer.WriteString("type", "text");
            }
        }

        private static void WriteTextPropertyWithSearch(Utf8JsonWriter writer, string propertyName)
        {
            using (writer.WriteObject(propertyName))
            {
                writer.WriteString("type", "text");
                using (writer.WriteObject("fields"))
                {
                    using (writer.WriteObject("ru"))
                    {
                        writer.WriteString("type", "text");
                        writer.WriteString("analyzer", "ru_analyzer");
                    }
                    using (writer.WriteObject("keyword"))
                    {
                        writer.WriteString("type", "keyword");
                        writer.WriteNumber("ignore_above", 256);
                    }
                }
            }
        }

        #endregion
    }
}
