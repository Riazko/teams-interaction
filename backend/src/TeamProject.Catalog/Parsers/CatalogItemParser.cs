using System.Text.Json;
using TeamProject.Catalog.Contract.Models;
using TeamProject.Catalog.Serializers;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Catalog.Parsers
{
    internal class CatalogItemParser
    {
        public static CatalogItemDTO Parse(JsonElement jsonElement)
        {
            var id = jsonElement.GetProperty(CatalogItemFieldName.ID).GetGuid();
            var isActive = jsonElement.GetProperty(CatalogItemFieldName.IS_ACTIVE).GetBoolean();
            var eduYear = jsonElement.GetProperty(CatalogItemFieldName.EDU_YEAR).GetInt32();
            var eduTerm = jsonElement.GetProperty(CatalogItemFieldName.EDU_TERM).GetInt32();
            var title = jsonElement.GetProperty(CatalogItemFieldName.TITLE).GetString()!;
            var projectKind = jsonElement.GetProperty(CatalogItemFieldName.PROJECT_KIND).GetString()!;
            var passportNumber = jsonElement.GetProperty(CatalogItemFieldName.PASSPORT_NUMBER).GetString()!;
            var instanceNumber = jsonElement.GetProperty(CatalogItemFieldName.INSTANCE_NUMBER).GetInt32();

            int projectId = 0;

            if (jsonElement.TryGetProperty(CatalogItemFieldName.PROJECT_ID, out var jsonProjectId))
            {
                projectId = jsonProjectId.GetInt32();
            }

            string? description = null;

            if (jsonElement.TryGetProperty(CatalogItemFieldName.DESCRIPTION, out var jsonDescription))
            {
                description = jsonDescription.GetString();
            }

            var customerOrganizationName = jsonElement.GetProperty(CatalogItemFieldName.CUSTOMER_ORG_NAME).GetString()!;
            var numberOfIterations = jsonElement.GetProperty(CatalogItemFieldName.NUMBER_OF_ITERATIONS).GetInt32();
            var numberOfStudents = jsonElement.GetProperty(CatalogItemFieldName.NUMBER_OF_STUDENTS).GetInt32();

            var mainProgramHead = ParsePrimaryProgramHead(jsonElement);
            var mainCurator = ParsePrimaryCurator(jsonElement);
            var additionalCurators = ParseAdditionalCurators(jsonElement);
            var students = ParseStudents(jsonElement);
            var programIds = ParseProgramIds(jsonElement);
            var userIds = ParseUserIds(jsonElement);

            var entity = new CatalogItemDTO
            {
                Id = new InstanceId(id),
                ProjectId = new ProjectId(projectId),
                EduYear = new EduYear(eduYear),
                EduTerm = new EduTerm(eduTerm),
                IsActive = isActive,
                ProjectKind = ProjectKind.Parse(projectKind),
                Title = title,
                PassportNumber = new ProjectPassportNumber(passportNumber),
                ShortTitles = ParseShortTitles(jsonElement),
                TitlesForDiploma = ParseDiplomaTitles(jsonElement),
                Description = description,
                CustomerOrganizationId = null,
                CustomerOrganizationName = customerOrganizationName,
                InstanceNumber = new InstanceNumber(instanceNumber),
                NumberOfIterations = numberOfIterations,
                NumberOfStudents = numberOfStudents,
                MainProgramHead = mainProgramHead,
                MainCurator = mainCurator,
                AdditionalCurators = additionalCurators,
                Students = students,
                ProgramIds = programIds,
                UserIds = userIds,
            };

            return entity;
        }

        private static List<string> ParseShortTitles(JsonElement jsonElement)
        {
            List<string> titles = [];
            if (jsonElement.TryGetProperty(CatalogItemFieldName.SHORT_TITLES, out var jsonElementTitles))
            {
                if (jsonElementTitles.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElementTitle in jsonElementTitles.EnumerateArray())
                    {
                        var title = jsonElementTitle.GetString();

                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            titles.Add(title);
                        }
                    }
                }
            }
            return titles;
        }

        private static List<string> ParseDiplomaTitles(JsonElement jsonElement)
        {
            List<string> titles = [];
            if (jsonElement.TryGetProperty(CatalogItemFieldName.TITLES_FOR_DIPLOMA, out var jsonElementTitles))
            {
                if (jsonElementTitles.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElementTitle in jsonElementTitles.EnumerateArray())
                    {
                        var title = jsonElementTitle.GetString();

                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            titles.Add(title);
                        }
                    }
                }
            }
            return titles;
        }

        private static CatalogItemDTO.PrimaryProgramHead? ParsePrimaryProgramHead(JsonElement jsonElement)
        {
            if (jsonElement.TryGetProperty(CatalogItemFieldName.MAIN_PROGRAM_HEAD, out var jsonElementProgramHead))
            {
                if (jsonElementProgramHead.ValueKind == JsonValueKind.Object)
                {
                    //UserGuid? id = null;
                    //string? personName = null;

                    if (jsonElementProgramHead.TryGetProperty(CatalogItemFieldName.ID, out var jsonElementId) && jsonElementId.TryGetGuid(out var userId))
                    {
                        var id = new UserGuid(userId);

                        return new(id);
                    }

                    //if (jsonElementProgramHead.TryGetProperty(CatalogItemFieldName.PERSON_NAME, out var jsonElementPersonName))
                    //{
                    //    personName = jsonElementPersonName.GetString();
                    //}

                    //if (id is not null && !string.IsNullOrWhiteSpace(personName))
                    //{
                    //    return new(id, personName);
                    //}
                }
            }
            return null;
        }

        private static CatalogItemDTO.PrimaryCurator? ParsePrimaryCurator(JsonElement jsonElement)
        {
            if (jsonElement.TryGetProperty(CatalogItemFieldName.MAIN_CURATOR, out var jsonElementCurator))
            {
                if (jsonElementCurator.ValueKind == JsonValueKind.Object)
                {
                    UserGuid? id = null;
                    string? personName = null;
                    string? avatarUrl = null;
                    bool isExternal = false;

                    if (jsonElementCurator.TryGetProperty(CatalogItemFieldName.ID, out var jsonElementCuratorId) && jsonElementCuratorId.TryGetGuid(out var curatorUserId))
                    {
                        id = new UserGuid(curatorUserId);
                    }

                    if (jsonElementCurator.TryGetProperty(CatalogItemFieldName.PERSON_NAME, out var jsonElementCuratorPersonName))
                    {
                        personName = jsonElementCuratorPersonName.GetString();
                    }

                    if (jsonElementCurator.TryGetProperty(CatalogItemFieldName.PERSON_AVATAR_URL, out var jsonElementCuratorAvatarUrl))
                    {
                        avatarUrl = jsonElementCuratorAvatarUrl.GetString();
                    }

                    if (jsonElementCurator.TryGetProperty(CatalogItemFieldName.CURATOR_IS_EXTERNAL, out var jsonElementCuratorIsExternal))
                    {
                        isExternal = jsonElementCuratorIsExternal.ValueKind == JsonValueKind.True;
                    }

                    if (!string.IsNullOrWhiteSpace(personName))
                    {
                        return new(id, personName, avatarUrl, isExternal);
                    }
                }
            }
            return null;
        }

        private static List<CatalogItemDTO.Curator> ParseAdditionalCurators(JsonElement jsonElement)
        {
            var result = new List<CatalogItemDTO.Curator>();

            if (jsonElement.TryGetProperty(CatalogItemFieldName.ADDITIONAL_CURATORS, out var jsonElementAdditionalCurators))
            {
                if (jsonElementAdditionalCurators.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElementCurator in jsonElementAdditionalCurators.EnumerateArray())
                    {
                        if (jsonElementCurator.ValueKind == JsonValueKind.Object)
                        {
                            string? personName = null;
                            string? avatarUrl = null;

                            if (jsonElementCurator.TryGetProperty(CatalogItemFieldName.PERSON_NAME, out var jsonElementCuratorPersonName))
                            {
                                personName = jsonElementCuratorPersonName.GetString();
                            }

                            if (jsonElementCurator.TryGetProperty(CatalogItemFieldName.PERSON_AVATAR_URL, out var jsonElementCuratorAvatarUrl))
                            {
                                avatarUrl = jsonElementCuratorAvatarUrl.GetString();
                            }

                            if (!string.IsNullOrWhiteSpace(personName))
                            {
                                result.Add(new(null, personName, avatarUrl));
                            }
                        }
                    }
                }
            }
            return result;
        }

        private static List<CatalogItemDTO.Student> ParseStudents(JsonElement jsonElement)
        {
            var result = new List<CatalogItemDTO.Student>();

            if (jsonElement.TryGetProperty(CatalogItemFieldName.STUDENTS, out var jsonElementStudents))
            {
                if (jsonElementStudents.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElementStudent in jsonElementStudents.EnumerateArray())
                    {
                        if (jsonElementStudent.ValueKind == JsonValueKind.Object)
                        {
                            string? personName = null;
                            string? avatarUrl = null;
                            string? role = null;

                            if (jsonElementStudent.TryGetProperty(CatalogItemFieldName.PERSON_NAME, out var jsonElementCuratorPersonName))
                            {
                                personName = jsonElementCuratorPersonName.GetString();
                            }

                            if (jsonElementStudent.TryGetProperty(CatalogItemFieldName.PERSON_AVATAR_URL, out var jsonElementCuratorAvatarUrl))
                            {
                                avatarUrl = jsonElementCuratorAvatarUrl.GetString();
                            }

                            if (jsonElementStudent.TryGetProperty(CatalogItemFieldName.STUDENT_ROLE, out var jsonElementStudentRole))
                            {
                                role = jsonElementStudentRole.GetString();
                            }

                            if (!string.IsNullOrWhiteSpace(personName))
                            {
                                result.Add(new(null, personName, avatarUrl, role));
                            }
                        }
                    }
                }
            }
            return result;
        }

        private static List<ProgramId> ParseProgramIds(JsonElement jsonElement)
        {
            var result = new List<ProgramId>();

            if (jsonElement.TryGetProperty(CatalogItemFieldName.PROGRAM_IDS, out var jsonElementProgramIds))
            {
                if (jsonElementProgramIds.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElementProgramId in jsonElementProgramIds.EnumerateArray())
                    {
                        if (jsonElementProgramId.TryGetInt32(out var value))
                        {
                            result.Add(new ProgramId(value));
                        }
                        
                    }
                }
            }
            return result;
        }

        private static List<UserGuid> ParseUserIds(JsonElement jsonElement)
        {
            var result = new List<UserGuid>();

            if (jsonElement.TryGetProperty(CatalogItemFieldName.USER_GUIDS, out var jsonElementUserIds))
            {
                if (jsonElementUserIds.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElementUserId in jsonElementUserIds.EnumerateArray())
                    {
                        if (jsonElementUserId.TryGetGuid(out var value))
                        {
                            result.Add(new UserGuid(value));
                        }
                    }
                }
            }
            return result;
        }
    }
}
