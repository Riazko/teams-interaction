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
using TeamProject.Infrastructure.Auth;
using TeamProject.Platform.Settings;
using TeamProject.Shared;
using TeamProject.Showcase.Data.Entities;
using TeamProject.Showcase.DTO;
using TeamProject.Showcase.Queries;
using TeamProject.Showcase.Services;

namespace TeamProject.Showcase.Endpoints
{
    internal class GetShowcaseExternalEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/showcase", HandleAsync)
                .RequireAuthorization(AuthorizationPolicyName.Integrations)
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(Paginated<ShowcaseItemDTO>));
        }

        private class ShowcaseItemDTO
        {
            public Guid Id { get; init; }
            public int ProjectId { get; init; }
            public string ProjectTitle { get; init; } = null!;
            public IEnumerable<string> Programs { get; init; } = null!;
            public string? Customer { get; init; }
            public IEnumerable<string> Experts { get; init; } = null!;
            public string? ImageUrl { get; init; }
            public ProjectCategoriesDTO ProjectCategories { get; init; } = null!;
            public IEnumerable<string> ProjectCategoryTitles { get; init; } = null!;
            public ExtraProgramDTO? ExtraProgram { get; init; }
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "edu_year")] int? eduYear,
            [FromQuery(Name = "edu_term")] int? eduTerm,
            [FromQuery(Name = "program_id")] string[]? programIds,
            [FromQuery(Name = "extra_program_id")] string[]? extraProgramIds,
            [FromQuery(Name = "customer_org")] string[]? customerOrganizationNames,
            [FromQuery(Name = "search")] string? searchText,
            [FromQuery(Name = "page_num")] int? pageNumber,
            [FromQuery(Name = "page_size")] int? pageSize,
            IHostingSettings hostingSettings,
            GetShowcaseService showcaseService,
            ISystemUser user,
            CancellationToken cancellationToken)
        {
            var showcaseType = user.Name switch
            {
                "portal" => ShowcaseType.UnivercityShowcase,
                "edu-programs-site" => ShowcaseType.EducationalProgramShowcase,
                "lkp-showcase" => ShowcaseType.ExamplesShowcase,
                "digital-chair-showcase" => ShowcaseType.DigitalChairShowcase,
                _ => ShowcaseType.None,
            };

            if (showcaseType == ShowcaseType.None)
            {
                return Results.Forbid();
            }

            var pagination = new Pagination(pageNumber ?? 1, pageSize ?? 6);

            var query = new GetShowcaseQuery(pagination)
            {
                Status = "published",
                ShowcaseType = showcaseType,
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

            if ((programIds is not null) && (0 < programIds.Length))
            {
                query.ProgramIds = programIds.SelectMany(x => x.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(x => new ProgramId(int.Parse(x))));
            }

            if ((extraProgramIds is not null) && (0 < extraProgramIds.Length) && (showcaseType == ShowcaseType.DigitalChairShowcase))
            {
                query.ExtraProgramIds = extraProgramIds.SelectMany(x => x.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse));
            }

            if ((customerOrganizationNames is not null) && (0 < customerOrganizationNames.Length))
            {
                query.CustomerOrgNames = customerOrganizationNames.Select(x => new OrganizationName(x));
            }

            var result = await showcaseService.GetShowcaseAsync(query, cancellationToken);
            var items = result.Items.Select(entity => MapFromEntity(hostingSettings.ApiBaseUrl, entity));
            var responseDTO = new Paginated<ShowcaseItemDTO>(items, result.Total);

            return Results.Ok(responseDTO);
        }

        private static ShowcaseItemDTO MapFromEntity(string baseUrl, ShowcaseSiteEntity entity)
        {
            var categories = new List<string>();

            if (entity.IsDigital) categories.Add(ProjectCategories.Digital.GetTitle()!);
            if (entity.IsSocial) categories.Add(ProjectCategories.Social.GetTitle()!);
            if (entity.IsUmnots) categories.Add(ProjectCategories.Umnots.GetTitle()!);
            if (entity.IsDevelopment) categories.Add(ProjectCategories.Development.GetTitle()!);

            return new ShowcaseItemDTO()
            {
                Id = entity.Id.Value,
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
            };
        }
    }
}
