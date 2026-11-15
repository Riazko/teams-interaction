using System.Text.Json;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Contract.Models;

namespace TeamProject.Projects.Services.Parsers
{
    internal class ProjectParser(JsonElement jsonProject)
    {
        private const string CATEGORY_DIGITAL = "DIFA";
        private const string CATEGORY_SOCIAL = "SOCL";
        private const string CATEGORY_UMNOTS = "UNOC";
        private const string CATEGORY_DEVELOPMENT = "SDEV";

        public Project Parse()
        {
            var project = new Project()
            {
                Id = ParseProjectId(),
                EduPeriod = ParseEduPeriod(),
                Title = ParseProjectTitle(),
                Kind = ParseKind(),
                PassportNumber = ParsePassportNumber(),
                Customer = new Project.ProjectCustomer(ParseCustomerOrganizationId(), ParseCustomerOrganizationName(), ParseCustomerPerson()),
                Description = ParseDescription(),
                Criteria = ParseCriteria(),
                Experts = ParseExperts(),
                Goal = ParseGoal(),
                Result = ParseResult(),
                Attachments = ParseAttachments().ToArray().AsReadOnly(),
                ThematicGroups = ParseThematicGroups().ToArray().AsReadOnly(),
                ExternalCurator = ParseExternalCurator(),
                Categories = ParseCategories(),
                ProjectExperts = ParseProjectExperts().ToArray().AsReadOnly(),
                ExtraProgram = ParseExtraProgram(),
            };

            return project;
        }

        private ProjectId ParseProjectId() => new(jsonProject.GetProperty("id").GetInt32());

        private EduPeriod ParseEduPeriod()
        {
            var jsonSemester = jsonProject.GetProperty("semester");

            if (jsonSemester.ValueKind == JsonValueKind.Object)
            {
                var eduYear = new EduYear(jsonSemester.GetProperty("year").GetInt32());
                var eduTerm = new EduTerm(jsonSemester.GetProperty("term").GetInt32());

                return new EduPeriod(eduYear, eduTerm);
            }

            throw new ArgumentException("Semester field has invalid value");
        }

        private ProjectKind ParseKind()
        {
            if (jsonProject.GetProperty("is_multi").GetBoolean())
            {
                return jsonProject.GetProperty("is_kernel").GetBoolean()
                    ? ProjectKind.CORE
                    : ProjectKind.INTERPROGRAM;
            }
            return ProjectKind.MONOPROGRAM;
        }

        private string ParseProjectTitle()
        {
            var value = jsonProject
                .GetProperty("title")
                .GetString();

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Project title must be not empty");
            }

            return value;
        }

        private OrganizationId ParseCustomerOrganizationId()
        {
            if (jsonProject.TryGetProperty("partner_org_id", out var jsonOrgId))
            {
                if (Guid.TryParse(jsonOrgId.GetString(), out var orgId))
                {
                    return new(orgId);
                }
            }
            throw new ArgumentException("Customer organization identifier must be set");
        }

        private OrganizationName ParseCustomerOrganizationName()
        {
            var value = jsonProject.GetProperty("partner").GetString();

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Customer organization must be set");
            }

            return new(value);
        }

        private Project.ProjectPerson? ParseCustomerPerson()
        {
            // В поле "partner_person" может оказаться пустой объект. Надо это корректно обработать.

            var jsonPerson = jsonProject.GetProperty("partner_person");

            UserGuid? personId = null;
            string? name = null;
            EmailAddress? email = null;
            PhoneNumber? phone = null;

            if (jsonPerson.TryGetProperty("fullname", out var jsonPersonFullname))
            {
                name = ConvertEmptyStringToNull(jsonPersonFullname.GetString());
            }

            if (jsonPerson.TryGetProperty("external_id", out var jsonPersonId))
            {
                if (jsonPersonId.TryGetGuid(out var guidPersonId))
                {
                    personId = new UserGuid(guidPersonId);
                }
            }

            if (jsonPerson.TryGetProperty("username", out var jsonPersonEmail))
            {
                var strPersonEmail = ConvertEmptyStringToNull(jsonPersonEmail.GetString());

                if (!string.IsNullOrEmpty(strPersonEmail))
                {
                    email = EmailAddress.From(strPersonEmail);
                }
            }

            if (jsonPerson.TryGetProperty("phone", out var jsonPersonPhone))
            {
                var strPersonPhone = ConvertEmptyStringToNull(jsonPersonPhone.GetString());

                if (!string.IsNullOrEmpty(strPersonPhone))
                {
                    phone = PhoneNumber.From(strPersonPhone);
                }
            }

            if ((personId is not null) && !string.IsNullOrWhiteSpace(name))
            {
                return new(personId, name, email, phone);
                
            }
            return null;
        }

        private ProjectPassportNumber ParsePassportNumber()
        {
            var value = jsonProject.GetProperty("passport_number").GetString();

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Project passport number must be not empty");
            }
            return new(value);
        }

        private string? ParseDescription() => GetNullableStringProperty(jsonProject, "description");

        private string? ParseResult() => GetNullableStringProperty(jsonProject, "result");

        private string? ParseCriteria() => GetNullableStringProperty(jsonProject, "criteria");

        private string? ParseExperts() => GetNullableStringProperty(jsonProject, "experts");

        private string? ParseGoal() => GetNullableStringProperty(jsonProject, "goal");

        private List<Project.ProjectAttachment> ParseAttachments()
        {
            List<Project.ProjectAttachment> resilt = [];
            var jsonAttachments = jsonProject.GetProperty("attachments");

            if (jsonAttachments.ValueKind == JsonValueKind.Array)
            {
                foreach (var jsonAttachment in jsonAttachments.EnumerateArray())
                {
                    var id = jsonAttachment.GetProperty("id").GetInt32();
                    var title = jsonAttachment.GetProperty("name").GetString();
                    var link = jsonAttachment.GetProperty("link").GetString();

                    if (string.IsNullOrEmpty(title))
                    {
                        throw new ArgumentException("Project attachment title must be set");
                    }

                    if (string.IsNullOrEmpty(link))
                    {
                        throw new ArgumentException("Project attachment link must be set");
                    }

                    if (Uri.TryCreate(link, UriKind.RelativeOrAbsolute, out var uri))
                    {
                        resilt.Add(new Project.ProjectAttachment(id, title, uri));
                    }
                    else
                    {
                        throw new ArgumentException("Project attachment link has invalid format");
                    }
                }
            }
            return resilt;
        }

        private Project.ProjectPerson? ParseExternalCurator()
        {
            UserGuid? id = null;
            string? name = null;
            EmailAddress? email = null;
            PhoneNumber? phone = null;

            if (jsonProject.TryGetProperty("ext_curator", out var jsonPerson))
            {
                if (jsonPerson.ValueKind == JsonValueKind.Object)
                {
                    if (jsonPerson.TryGetProperty("external_id", out var jsonPersonGuid))
                    {
                        if (jsonPersonGuid.TryGetGuid(out var guid))
                        {
                            id = new UserGuid(guid);
                        }
                    }

                    if (jsonPerson.TryGetProperty("fullname", out var jsonPersonFullname))
                    {
                        name = ConvertEmptyStringToNull(jsonPersonFullname.GetString());
                    }

                    if (jsonPerson.TryGetProperty("username", out var jsonPersonEmail))
                    {
                        var strPersonEmail = ConvertEmptyStringToNull(jsonPersonEmail.GetString());

                        if (!string.IsNullOrEmpty(strPersonEmail))
                        {
                            email = EmailAddress.From(strPersonEmail);
                        }
                    }

                    if (jsonPerson.TryGetProperty("phone", out var jsonPersonPhone))
                    {
                        var strPersonPhone = ConvertEmptyStringToNull(jsonPersonPhone.GetString());

                        if (!string.IsNullOrEmpty(strPersonPhone))
                        {
                            phone = PhoneNumber.From(strPersonPhone);
                        }
                    }
                }
            }

            if ((id is not null) && !string.IsNullOrWhiteSpace(name))
            {
                return new(id, name, email, phone);

            }
            return null;
        }

        private ProjectCategories ParseCategories()
        {
            ProjectCategories categories = ProjectCategories.None;

            if (jsonProject.TryGetProperty("categories", out var jsonCategories))
            {
                if (jsonCategories.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonCategory in jsonCategories.EnumerateArray())
                    {
                        var id = jsonCategory.GetProperty("id").GetString();

                        if (CATEGORY_DIGITAL.Equals(id))
                        {
                            categories |= ProjectCategories.Digital;
                        }
                        else if (CATEGORY_SOCIAL.Equals(id))
                        {
                            categories |= ProjectCategories.Social;
                        }
                        else if (CATEGORY_UMNOTS.Equals(id))
                        {
                            categories |= ProjectCategories.Umnots;
                        }
                        else if (CATEGORY_DEVELOPMENT.Equals(id))
                        {
                            categories |= ProjectCategories.Development;
                        }
                    }
                }
            }
            return categories;
        }

        private List<Project.ProjectThematicGroup> ParseThematicGroups()
        {
            List<Project.ProjectThematicGroup> result = [];

            if (jsonProject.TryGetProperty("programs", out var jsonPrograms))
            {
                if (jsonPrograms.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonProgram in jsonPrograms.EnumerateArray())
                    {
                        result.Add(new ThematicGroupParser(jsonProgram).Parse());
                    }
                }
            }
            return result;
        }

        private List<Project.ProjectExpert> ParseProjectExperts()
        {
            List<Project.ProjectExpert> result = [];
            var emails = new HashSet<string>();

            if (jsonProject.TryGetProperty("project_experts", out var jsonExperts))
            {
                if (jsonExperts.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonExpert in jsonExperts.EnumerateArray())
                    {
                        var personId = jsonExpert.GetProperty("person_id").GetGuid();
                        var personName = jsonExpert.GetProperty("fio").GetString();
                        var personEmail = jsonExpert.GetProperty("email").GetString();
                        var personPhone = jsonExpert.GetProperty("phone").GetString();
                        var orgId = jsonExpert.GetProperty("org").GetProperty("ext_id").GetGuid();
                        var orgName = jsonExpert.GetProperty("org").GetProperty("name").GetString();

                        if (string.IsNullOrEmpty(personName) || string.IsNullOrEmpty(personEmail) || string.IsNullOrEmpty(orgName) || emails.Contains(personEmail)) continue;

                        var expert = new Project.ProjectExpert(
                            new UserGuid(personId),
                            personName,
                            new OrganizationId(orgId),
                            new OrganizationName(orgName),
                            EmailAddress.From(personEmail),
                            string.IsNullOrEmpty(personPhone) ? null : PhoneNumber.From(personPhone));

                        result.Add(expert);
                    }
                }
            }
            return result;
        }

        private Project.ProjectExtraProgram? ParseExtraProgram()
        {
            if (jsonProject.TryGetProperty("sup_program", out var jsonProgram))
            {
                if (jsonProgram.ValueKind == JsonValueKind.Object)
                {
                    var id = jsonProgram.GetProperty("external_id").GetInt32();
                    var code = jsonProgram.GetProperty("code").GetString();
                    var name = jsonProgram.GetProperty("name").GetString();

                    if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(name))
                    {
                        return new(id, code, name);
                    }
                }
            }
            return null;
        }

        private static string? GetNullableStringProperty(JsonElement jsonElement, string fieldname) => ConvertEmptyStringToNull(jsonElement.GetProperty(fieldname).GetString());

        /// <summary>
        /// Замена пустой строки на null
        /// </summary>
        private static string? ConvertEmptyStringToNull(string? value) => value == string.Empty ? null : value;
    }
}
