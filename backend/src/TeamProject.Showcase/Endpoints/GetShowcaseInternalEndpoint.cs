using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Modules.LowLevel.Contract;
using TeamProject.Platform.Settings;
using TeamProject.Shared;
using TeamProject.Showcase.Data.Entities;
using TeamProject.Showcase.DTO;
using TeamProject.Showcase.Queries;
using TeamProject.Showcase.Services;

namespace TeamProject.Showcase.Endpoints
{
    internal class GetShowcaseInternalEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/showcase", HandleAsync)
                .RequireAuthorization()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(Paginated<ShowcaseItemDTO>));
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "status")] string? status,
            [FromQuery(Name = "edu_year")] int? eduYear,
            [FromQuery(Name = "edu_term")] int? eduTerm,
            [FromQuery(Name = "program_id")] string[]? programIds,
            [FromQuery(Name = "extra_program_id")] string[]? extraProgramIds,
            [FromQuery(Name = "customer_org")] string[]? customerOrganizationNames,
            [FromQuery(Name = "category")] string[]? categories,
            [FromQuery(Name = "has_experts")] string? hasExperts,
            [FromQuery(Name = "experts_score")] string[]? expertsScores,
            [FromQuery(Name = "external_curator")] string? externalCurator,
            [FromQuery(Name = "difficulty_level")] string[]? difficultyLevels,
            [FromQuery(Name = "showcase_id")] int[]? showcaseIds,
            [FromQuery(Name = "search")] string? searchText,
            [FromQuery(Name = "page_num")] int? pageNumber,
            [FromQuery(Name = "page_size")] int? pageSize,
            IHostingSettings hostingSettings,
            GetShowcaseService showcaseService,
            ILowLevelModuleAPI lowLevelModuleAPI,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            bool isProgramHead = await lowLevelModuleAPI.IsUserAProgramHead(user.Guid, cancellationToken);

            var query = new GetShowcaseQuery(new Pagination(pageNumber ?? 1, pageSize ?? 6))
            {
                Status = status,
                SearchText = searchText,
            };

            if (eduYear.HasValue)
            {
                query.EduYear = new EduYear(eduYear.Value);

                if (eduTerm.HasValue)
                {
                    query.EduTerm = new EduTerm(eduTerm.Value);
                }
            }

            if (programIds is not null)
            {
                query.ProgramIds = programIds.Select(x => new ProgramId(int.Parse(x)));
            }

            if (extraProgramIds is not null)
            {
                query.ExtraProgramIds = extraProgramIds.Select(int.Parse);
            }

            if (categories is not null) // приоритетный способ
            {
                if (categories.Contains(ProjectCategories.Digital.GetTitle()))
                {
                    query.Categories |= ProjectCategories.Digital;
                }
                if (categories.Contains(ProjectCategories.Social.GetTitle()))
                {
                    query.Categories |= ProjectCategories.Social;
                }
                if (categories.Contains(ProjectCategories.Umnots.GetTitle()))
                {
                    query.Categories |= ProjectCategories.Umnots;
                }
                if (categories.Contains(ProjectCategories.Development.GetTitle()))
                {
                    query.Categories |= ProjectCategories.Development;
                }
            }

            query.OnlyWithExperts = !string.IsNullOrEmpty(hasExperts) && hasExperts.Equals("true", StringComparison.OrdinalIgnoreCase);

            query.OnlyWithExternalCurator = !string.IsNullOrEmpty(externalCurator) && externalCurator.Equals("true", StringComparison.OrdinalIgnoreCase);

            if (expertsScores is not null)
            {
                var scoresConditions = new List<GetShowcaseQuery.ScoresPeriod>();

                foreach (var x in expertsScores)
                {
                    var minmax = x.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    if (minmax.Length != 2)
                    {
                        throw new ArgumentException("Invalid filter value");
                    }

                    scoresConditions.Add(new GetShowcaseQuery.ScoresPeriod(int.Parse(minmax[0]), int.Parse(minmax[1])));
                }
                query.ExpertsScores = scoresConditions;
            }

            if (difficultyLevels is not null)
            {
                query.DifficultyLevels = difficultyLevels.Select(ProjectLevel.Parse);
            }

            if (customerOrganizationNames is not null && 0 < customerOrganizationNames.Length)
            {
                query.CustomerOrgNames = customerOrganizationNames.Select(x => new OrganizationName(x));
            }

            if (isProgramHead || user.IsReader)
            {
                if (showcaseIds is not null && 0 < showcaseIds.Length)
                {
                    var showcaseTypes = ShowcaseType.None;

                    foreach (var showcaseId in showcaseIds)
                    {
                        showcaseTypes |= (ShowcaseType)showcaseId;
                    }

                    query.ShowcaseType = showcaseTypes;
                }
            }
            else
            {
                query.ShowcaseType = ShowcaseType.ForStudentsShowcase;
                query.Status = "published"; // показывать только в статусе "Опубликован"
            }

            if (isProgramHead && !user.IsReader)
            {
                query.ProgramHeadUserId = user.Guid;
            }

            var result = await showcaseService.GetShowcaseAsync(query, cancellationToken);
            var items = result.Items.Select(entity => MapFromEntity(hostingSettings.ApiBaseUrl, entity));

            return Results.Ok(new Paginated<ShowcaseItemDTO>(items, result.Total));
        }

        private static ShowcaseItemDTO MapFromEntity(string baseUrl, ShowcaseSiteEntity entity)
        {

            List<int> showcases = [];
            foreach (var showcase in availableShowcases)
            {
                if (entity.Showcases.HasFlag(showcase))
                {
                    showcases.Add((int)showcase);
                }
            }

            var categories = new List<string>();

            if (entity.IsDigital) categories.Add(ProjectCategories.Digital.GetTitle()!);
            if (entity.IsSocial) categories.Add(ProjectCategories.Social.GetTitle()!);
            if (entity.IsUmnots) categories.Add(ProjectCategories.Umnots.GetTitle()!);
            if (entity.IsDevelopment) categories.Add(ProjectCategories.Development.GetTitle()!);

            return new ShowcaseItemDTO()
            {
                Id = entity.Id.Value,
                Status = entity.Status,
                ProjectId = entity.ProjectId.Value,
                ProjectTitle = entity.ProjectTitle,
                ProjectCategories = new ProjectCategoriesDTO()
                {
                    IsDigital = entity.IsDigital,
                    IsSocial = entity.IsSocial,
                    IsDevelopment = entity.IsDevelopment,
                    IsUmnots = entity.IsUmnots,
                },
                ProjectCategoryTitles = categories,
                ImageUrl = entity.ImageId is not null ? $"{baseUrl}/api/showcase/files/{entity.ImageId.Value}/download" : null,
                Customer = entity.CustomerOrganizationName.Value,
                Experts = entity.ExpertOrganizations.Select(x => x.Value),
                Programs = entity.EduPrograms.Select(program => program.Title),
                ExtraProgram = entity.ExtraProgram is not null ? new ExtraProgramDTO(entity.ExtraProgram.Id, entity.ExtraProgram.Code, entity.ExtraProgram.Name) : null,
                ExpertsScore = entity.ExpertsScore,
                DifficultyLevel = entity.DifficultyLevel?.ToString(),
                ShowcaseIds = showcases,
            };
        }

        private static readonly List<ShowcaseType> availableShowcases =
        [
            ShowcaseType.EducationalProgramShowcase,
            ShowcaseType.DigitalChairShowcase,
            ShowcaseType.UnivercityShowcase,
            ShowcaseType.ExamplesShowcase,
            ShowcaseType.ForStudentsShowcase
        ];

        private record ShowcaseItemDTO
        {
            public Guid Id { get; init; }
            public string Status { get; init; } = null!;
            public int ProjectId { get; init; }
            public string? ProjectTitle { get; init; }
            public IEnumerable<string> Programs { get; init; } = null!;
            public string? Customer { get; init; }
            public IEnumerable<string> Experts { get; init; } = null!;
            public string? ImageUrl { get; init; }
            public ProjectCategoriesDTO ProjectCategories { get; init; } = null!;
            public IEnumerable<string> ProjectCategoryTitles { get; init; } = null!;
            public ExtraProgramDTO? ExtraProgram { get; init; }
            public IEnumerable<int> ShowcaseIds { get; init; } = null!;
            public int? ExpertsScore { get; init; }
            public string? DifficultyLevel { get; init; }
        }
    }
}
