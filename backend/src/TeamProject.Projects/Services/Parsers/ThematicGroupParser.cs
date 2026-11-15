using System.Text.Json;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Projects.Contract.Models;

namespace TeamProject.Projects.Services.Parsers
{
    internal class ThematicGroupParser(JsonElement jsonThematicGroup)
    {
        private const string PROJECT_CATEGORY_THEORETICAL = "DSCV";
        private const string PROJECT_CATEGORY_APPLIED = "APPL";

        public Project.ProjectThematicGroup Parse()
        {
            return new()
            {
                Id = ParseId(),
                ProgramId = ParseProgramId(),
                IsMain = ParseProgramIsMain(),
                ShortTitle = ParseShortTitle(),
                TitleForDiploma = ParseTitleForDiploma(),
                Category = ParseCategory(),
                Level = ParseLevel(),
                Description = ParseDescription(),
                Result = ParseResult(),
                Criteria = ParseCriteria(),
                Experts = ParseExperts(),
                Resources = ParseResources().ToArray().AsReadOnly(),
                Competences = ParseCompetences(),
                CompetencyBasedRoles = ParseCompetencyBasedRoles().ToArray().AsReadOnly(),
            };
        }

        private ThematicGroupId ParseId() => new(jsonThematicGroup.GetProperty("id").GetInt32());

        private ProgramId ParseProgramId() => new(jsonThematicGroup.GetProperty("program").GetProperty("upop_id").GetInt32());

        private bool ParseProgramIsMain() => jsonThematicGroup.GetProperty("is_main").GetBoolean();

        private string ParseShortTitle()
        {
            var value = jsonThematicGroup.GetProperty("project_short_name").GetString();

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Project short title must be non-empty");
            }

            return value;
        }

        private string ParseTitleForDiploma()
        {
            var value = jsonThematicGroup.GetProperty("student_diploma_name").GetString();

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Project title for a diploma must be non-empty");
            }

            return value;
        }

        private ProjectLevel ParseLevel()
        {
            var value = jsonThematicGroup.GetProperty("level").GetString() ?? throw new ArgumentException("Project level must me not empty");

            return ProjectLevel.Parse(value);
        }

        private ProjectCategory ParseCategory()
        {
            var value = jsonThematicGroup.GetProperty("work_type").GetString();

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Project category must me not empty");
            }

            return value switch
            {
                PROJECT_CATEGORY_THEORETICAL => ProjectCategory.THEORETICAL,
                PROJECT_CATEGORY_APPLIED => ProjectCategory.APPLIED,
                _ => throw new ArgumentException("Unknown project category"),
            };
        }

        private string? ParseDescription() => ConvertEmptyStringToNull(jsonThematicGroup.GetProperty("description").GetString());

        private string? ParseResult() => ConvertEmptyStringToNull(jsonThematicGroup.GetProperty("result").GetString());

        private string? ParseCriteria() => ConvertEmptyStringToNull(jsonThematicGroup.GetProperty("criteria").GetString());

        private string? ParseExperts() => ConvertEmptyStringToNull(jsonThematicGroup.GetProperty("experts").GetString());

        private string? ParseCompetences() => ConvertEmptyStringToNull(jsonThematicGroup.GetProperty("professional_competence_group_text").GetString());

        private List<Project.ProjectThematicGroupResource> ParseResources()
        {
            List<Project.ProjectThematicGroupResource> result = [];

            if (jsonThematicGroup.TryGetProperty("resources", out var jsonResources))
            {
                if (jsonResources.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonResource in jsonResources.EnumerateArray())
                    {
                        var name = jsonResource.GetProperty("resource").GetString();
                        var description = jsonResource.GetProperty("description").GetString();

                        if (!string.IsNullOrEmpty(name))
                        {
                            result.Add(new(name, description));
                        }
                    }
                }
            }
            return result;
        }

        private List<string> ParseCompetencyBasedRoles()
        {
            List<string> result = [];

            if (jsonThematicGroup.TryGetProperty("compet_roles", out var jsonRoles))
            {
                if (jsonRoles.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonRole in jsonRoles.EnumerateArray())
                    {
                        var title = jsonRole.GetProperty("title").GetString();

                        if (!string.IsNullOrEmpty(title))
                        {
                            result.Add(title);
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Замена пустой строки на null
        /// </summary>
        private static string? ConvertEmptyStringToNull(string? value) => value == string.Empty ? null : value;
    }
}
