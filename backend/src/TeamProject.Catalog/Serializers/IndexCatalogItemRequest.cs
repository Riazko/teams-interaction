using JsonWriterExtensions;
using System.Text.Json;
using TeamProject.Catalog.Contract.Models;
using TeamProject.Infrastructure.ElasticSearch;

namespace TeamProject.Catalog.Serializers
{
    internal class IndexCatalogItemRequest(CatalogItemDTO entity) : ElasticRequest
    {
        public override void WriteJson(Utf8JsonWriter writer)
        {
            using (writer.WriteObject())
            {
                writer.WriteString(CatalogItemFieldName.ID, entity.Id.Value);
                writer.WriteNumber(CatalogItemFieldName.PROJECT_ID, entity.ProjectId.Value);
                writer.WriteNumber(CatalogItemFieldName.INSTANCE_NUMBER, entity.InstanceNumber.Value);
                writer.WriteBoolean(CatalogItemFieldName.IS_ACTIVE, entity.IsActive);
                writer.WriteNumber(CatalogItemFieldName.EDU_YEAR, entity.EduYear.GetValue());
                writer.WriteNumber(CatalogItemFieldName.EDU_TERM, entity.EduTerm.GetValue());
                writer.WriteString(CatalogItemFieldName.TITLE, entity.Title);
                writer.WriteString(CatalogItemFieldName.PROJECT_KIND, entity.ProjectKind.ToString());
                writer.WriteString(CatalogItemFieldName.PASSPORT_NUMBER, entity.PassportNumber.ToString());
                writer.WriteString(CatalogItemFieldName.DESCRIPTION, entity.Description);

                //if (entity.CustomerOrganizationId is not null)
                //{
                //    writer.WriteString(CatalogItemFieldName.CUSTOMER_ORG_ID, entity.CustomerOrganizationId.Value);
                //}

                writer.WriteString(CatalogItemFieldName.CUSTOMER_ORG_NAME, entity.CustomerOrganizationName.ToString());

                using (writer.WriteArray(CatalogItemFieldName.SHORT_TITLES))
                {
                    foreach (var title in entity.ShortTitles)
                    {
                        writer.WriteStringValue(title);
                    }
                }
                using (writer.WriteArray(CatalogItemFieldName.TITLES_FOR_DIPLOMA))
                {
                    foreach (var title in entity.TitlesForDiploma)
                    {
                        writer.WriteStringValue(title);
                    }
                }

                if (entity.MainProgramHead is not null)
                {
                    using (writer.WriteObject(CatalogItemFieldName.MAIN_PROGRAM_HEAD))
                    {
                        writer.WriteString(CatalogItemFieldName.ID, entity.MainProgramHead.Id.ToString());
                    }
                }

                if (entity.MainCurator is not null)
                {
                    using (writer.WriteObject(CatalogItemFieldName.MAIN_CURATOR))
                    {
                        if (entity.MainCurator.UserId is not null)
                        {
                            writer.WriteString(CatalogItemFieldName.ID, entity.MainCurator.UserId.Value);
                        }

                        writer.WriteString(CatalogItemFieldName.PERSON_NAME, entity.MainCurator.PersonName);

                        if (!string.IsNullOrEmpty(entity.MainCurator.AvatarUrl))
                        {
                            writer.WriteString(CatalogItemFieldName.PERSON_AVATAR_URL, entity.MainCurator.AvatarUrl);
                        }

                        writer.WriteBoolean(CatalogItemFieldName.CURATOR_IS_EXTERNAL, entity.MainCurator.IsExternal);
                    }
                }

                using (writer.WriteArray(CatalogItemFieldName.ADDITIONAL_CURATORS))
                {
                    foreach (var curator in entity.AdditionalCurators)
                    {
                        using (writer.WriteObject())
                        {
                            writer.WriteString(CatalogItemFieldName.PERSON_NAME, curator.PersonName);

                            if (!string.IsNullOrEmpty(curator.AvatarUrl))
                            {
                                writer.WriteString(CatalogItemFieldName.PERSON_AVATAR_URL, curator.AvatarUrl);
                            }
                        }
                    }
                }

                using (writer.WriteArray(CatalogItemFieldName.STUDENTS))
                {
                    foreach (var student in entity.Students)
                    {
                        using (writer.WriteObject())
                        {
                            writer.WriteString(CatalogItemFieldName.PERSON_NAME, student.PersonName);

                            if (!string.IsNullOrEmpty(student.AvatarUrl))
                            {
                                writer.WriteString(CatalogItemFieldName.PERSON_AVATAR_URL, student.AvatarUrl);
                            }

                            if (!string.IsNullOrEmpty(student.Role))
                            {
                                writer.WriteString(CatalogItemFieldName.STUDENT_ROLE, student.Role);
                            }
                        }
                    }
                }

                using (writer.WriteArray(CatalogItemFieldName.PROGRAM_IDS))
                {
                    foreach (var programId in entity.ProgramIds)
                    {
                        writer.WriteNumberValue(programId.Value);
                    }
                }

                using (writer.WriteArray(CatalogItemFieldName.USER_GUIDS))
                {
                    foreach (var userId in entity.UserIds)
                    {
                        writer.WriteStringValue(userId.Value);
                    }
                }

                writer.WriteNumber(CatalogItemFieldName.NUMBER_OF_ITERATIONS, entity.NumberOfIterations);
                writer.WriteNumber(CatalogItemFieldName.NUMBER_OF_STUDENTS, entity.NumberOfStudents);
            }
        }
    }
}
