using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.DTO.Outgoing.ProjectClosing;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Platform.Settings;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Showcase
{
    public class GetShowcaseSiteEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/showcase/{id}", HandleAsync)
                .AllowAnonymous()
                .WithSummary("Получить данные для сайта-визитки заданного экземпляра проекта")
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(ShowcaseSiteDTO));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            IHostingSettings hostingSettings,
            TeamProjectDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            // TODO: возможно, нужны проверки? На доступ к данным неопубликованной визитки, к примеру?

            var feedbacks = await dbContext.ProjectInstanceExternalFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == projectInstance.Id)
                .ToArrayAsync(cancellationToken);

            var industryExperts = await dbContext.ProjectInstanceResultExperts
                .Where(x => x.InstanceId == projectInstance.Id)
                .OrderBy(x => x.OrganizationName)
                .ToArrayAsync(cancellationToken);

            var customerFeedback = feedbacks.Where(x => x.Role == "customer").FirstOrDefault();
            var expertsFeedbacks = feedbacks.Where(x => x.Role == "expert");

            var dto = new ShowcaseSiteDTO()
            {
                Id = projectInstance.Id.Value,
                EduYear = projectInstance.EduPeriod.Year.GetValue(),
                EduTerm = projectInstance.EduPeriod.Term.GetValue(),
                ProjectId = projectInstance.Project.Id.Value,
                ProjectTitle = projectInstance.ProjectTitleForSite ?? projectInstance.Project.Title,
                ProjectGoal = projectInstance.ProjectGoalForSite ?? projectInstance.Project.Goal,
                ProjectResult = projectInstance.ProjectResultForSite ?? projectInstance.Project.Result,
                ProjectCategoryTitles = projectInstance.Project.Categories.GetTitles(),
                ProjectCategories = new ShowcaseSiteProjectCategoriesDTO()
                {
                    IsDigital = projectInstance.Project.Categories.HasFlag(ProjectCategories.Digital),
                    IsSocial = projectInstance.Project.Categories.HasFlag(ProjectCategories.Social),
                    IsUmnots = projectInstance.Project.Categories.HasFlag(ProjectCategories.Umnots),
                    IsDevelopment = projectInstance.Project.Categories.HasFlag(ProjectCategories.Development),
                },
                Programs = MapPrograms(projectInstance),
                ZPFeedback = projectInstance.AdminFeedback,
                Showcases = new ProjectInstanceResultShowcasesDTO()
                {
                    EducationalProgramShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.EducationalProgramShowcase),
                    DigitalChairShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.DigitalChairShowcase),
                    UnivercityShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.UnivercityShowcase),
                    ExamplesShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.ExamplesShowcase),
                    ForStudentsShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.ForStudentsShowcase),
                },
                MainImageUrl = projectInstance.MainImageForSite?.GetUrlForShowcaseSite(hostingSettings.ApiBaseUrl),
                AdditionalImageUrls = projectInstance.ImagesForSite.Select(x => x.GetUrlForShowcaseSite(hostingSettings.ApiBaseUrl)),
                Status = projectInstance.GetSitePublishingStage(),
                Customer = await MapCustomer(projectInstance, customerFeedback, cancellationToken),
                Curator = await MapCurator(projectInstance, cancellationToken),
                StudentTeam = await MapStudentTeam(projectInstance, cancellationToken),
                ProgramHead = await MapProgramHead(projectInstance, cancellationToken),
                Experts = await MapExperts(projectInstance, expertsFeedbacks, cancellationToken),
                IndustryExperts = MapIndustryExperts(industryExperts),
            };

            return Results.Ok(dto);
        }

        #region DTO

        public class ShowcaseSiteDTO
        {
            public Guid Id { get; set; }
            public string Status { get; set; } = null!;
            public int EduYear { get; set; }
            public int EduTerm { get; set; }
            public int ProjectId { get; set; }
            public string? ProjectTitle { get; set; }
            public string? ProjectGoal { get; set; }
            public string? ProjectResult { get; set; }
            public ShowcaseSiteProjectCategoriesDTO ProjectCategories { get; set; } = null!;
            public IEnumerable<string> ProjectCategoryTitles { get; set; } = null!;
            public string? MainImageUrl { get; set; }
            public IEnumerable<string> AdditionalImageUrls { get; set; } = null!;

            public IEnumerable<ShowcaseSiteEduProgramDTO> Programs { get; set; } = null!;
            public ShowcaseSiteCustomerDTO? Customer { get; set; } = null!;
            public IEnumerable<ShowcaseSiteExpertDTO> Experts { get; set; } = null!;
            public ShowcaseSiteProgramHeadDTO? ProgramHead { get; set; }
            public ShowcaseSiteCuratorDTO? Curator { get; set; } = null!;
            public IEnumerable<ShowcaseSiteIndustryExpertDTO> IndustryExperts { get; set; } = null!;
            public ShowcaseSiteStudentTeamDTO StudentTeam { get; set; } = null!;
            public string? ZPFeedback { get; set; }

            public ProjectInstanceResultShowcasesDTO Showcases { get; set; } = null!;
        }

        public class ShowcaseSiteProgramHeadDTO
        {
            public string? PersonName { get; set; }
            public string? Feedback { get; set; }
        }

        public record ShowcaseSiteProjectCategoriesDTO
        {
            public bool IsDigital { get; init; }
            public bool IsSocial { get; init; }
            public bool IsUmnots { get; init; }
            public bool IsDevelopment { get; init; }
        }

        public class ShowcaseSiteExpertDTO
        {
            public Guid? PersonId { get; set; }
            public Guid? OrgId { get; set; }
            public string? OrgName { get; set; }
            public string? OrgLogoUrl { get; set; }
            public string? JobPosition { get; set; }
            public string? PersonName { get; set; }
            public string? Feedback { get; set; }
        }

        public class ShowcaseSiteIndustryExpertDTO
        {
            public string? OrgName { get; set; }
            public string? JobPosition { get; set; }
            public string? PersonName { get; set; }
            public string? Feedback { get; set; }
        }

        public record ShowcaseSiteEduProgramDTO(int Id, string Title);

        public class ShowcaseSiteCuratorDTO
        {
            public string? OrgName { get; set; }
            public string? OrgLogoUrl { get; set; }
            public string? PersonName { get; set; }
            public string? Feedback { get; set; }
        }

        public class ShowcaseSiteCustomerDTO
        {
            public string? OrgName { get; set; }
            public string? OrgLogoUrl { get; set; }
            public string? PersonName { get; set; }
            public string? JobPosition { get; set; }
            public string? Feedback { get; set; }
        }

        public record ShowcaseSiteStudentTeamDTO(IEnumerable<ShowcaseSiteStudentDTO> Students, string? Feedback);

        public record ShowcaseSiteStudentDTO(string? PersonName, string? Role, string? CompetencyBasedRole);

        #endregion

        #region mappers

        private static async Task<ShowcaseSiteProgramHeadDTO> MapProgramHead(ProjectInstance instance, CancellationToken cancellationToken = default)
        {
            var dto = new ShowcaseSiteProgramHeadDTO()
            {
                Feedback = instance.ProgramHeadFeedback,
            };

            if (instance.ThematicGroups.Main.Program.ManagerId is not null)
            {
                var programManager = await instance.ThematicGroups.Main.Program.GetProgramManagerAsync(cancellationToken);

                dto.PersonName = programManager.FullName;
            }

            return dto;
        }

        private static async Task<ShowcaseSiteCuratorDTO?> MapCurator(ProjectInstance instance, CancellationToken cancellationToken = default)
        {
            if (instance.ThematicGroups.Main.CuratorId is not null)
            {
                var curator = await instance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                var dto = new ShowcaseSiteCuratorDTO()
                {
                    PersonName = curator.FullName,
                };

                if (instance.Project.ExternalCuratorId == instance.ThematicGroups.Main.CuratorId)
                {
                    // TODO: откуда-то вытаскивать организацию, должность и прочие данные внешнего куратора
                }
                else
                {
                    dto.OrgName = OrganizationName.URFU_NAME;
                    dto.OrgLogoUrl = OrganizationName.URFU_LOGO;
                }

                dto.Feedback = instance.CuratorFeedback;

                return dto;
            }
            return null;
        }

        private static async Task<ShowcaseSiteStudentTeamDTO> MapStudentTeam(ProjectInstance projectInstance, CancellationToken cancellationToken = default)
        {
            var tasks = projectInstance
                .GetParticipants()
                .Select(async x =>
                {
                    var person = await x.GetPersonAsync(cancellationToken);

                    return new ShowcaseSiteStudentDTO(person.FullName, x.Role, x.CompetencyBasedRole);
                });

            var students = await Task.WhenAll(tasks);

            return new ShowcaseSiteStudentTeamDTO(students, projectInstance.StudentsFeedback);
        }

        private static IEnumerable<ShowcaseSiteEduProgramDTO> MapPrograms(ProjectInstance instance)
        {
            yield return new(instance.ThematicGroups.Main.Program.Id.Value, instance.ThematicGroups.Main.Program.Title);

            foreach (var tg in instance.ThematicGroups.Additional)
            {
                yield return new(tg.Program.Id.Value, tg.Program.Title);
            }
        }

        private static IEnumerable<ShowcaseSiteIndustryExpertDTO> MapIndustryExperts(IEnumerable<ProjectInstanceResultExpertEntity> experts)
        {
            return experts.Select(x => new ShowcaseSiteIndustryExpertDTO()
            {
                OrgName = x.OrganizationName,
                PersonName = x.Fullname,
                JobPosition = x.Position,
                Feedback = x.Feedback,
            });
        }

        private static async Task<ShowcaseSiteCustomerDTO> MapCustomer(ProjectInstance projectInstance, ProjectInstanceExternalFeedback? customerFeedback, CancellationToken cancellationToken = default)
        {
            var dto = new ShowcaseSiteCustomerDTO()
            {
                OrgName = projectInstance.Project.CustomerOrganizationTitle.Value,
            };

            if (projectInstance.Project.CustomerUserGuid is not null)
            {
                var customer = await projectInstance.Project.GetCustomerAsync(cancellationToken);

                dto.PersonName = customer.FullName;
            }
            else if (projectInstance.Project.CustomerPersonName is not null)
            {
                dto.PersonName = projectInstance.Project.CustomerPersonName;
            }

            if (customerFeedback is not null)
            {
                dto.OrgLogoUrl = customerFeedback.OrganizationLogoUrl;
                dto.PersonName = customerFeedback.PersonName;
                dto.JobPosition = customerFeedback.JobPosition;
                dto.Feedback = customerFeedback.Feedback;
            }

            if (projectInstance.Project.CustomerOrganizationTitle.IsURFU)
            {
                dto.OrgLogoUrl = OrganizationName.URFU_LOGO;
            }

            return dto;
        }

        private static async Task<IEnumerable<ShowcaseSiteExpertDTO>> MapExperts(ProjectInstance projectInstance, IEnumerable<ProjectInstanceExternalFeedback> expertsFeedbacks, CancellationToken cancellationToken = default)
        {
            var dtos = new List<ShowcaseSiteExpertDTO>();

            foreach (var expert in projectInstance.Experts)
            {
                var person = await expert.GetPersonAsync(cancellationToken);

                var dto = new ShowcaseSiteExpertDTO()
                {
                    OrgId = expert.OrganizationId.Value,
                    OrgName = expert.OrganizationName,
                    PersonId = expert.PersonId,
                    PersonName = person.FullName,
                };

                var expertFeedback = expertsFeedbacks
                    .Where(x => x.PersonId == expert.PersonId)
                    .SingleOrDefault();

                if (expertFeedback is not null)
                {
                    dto.OrgLogoUrl = expertFeedback.OrganizationLogoUrl;
                    dto.PersonName = expertFeedback.PersonName;
                    dto.JobPosition = expertFeedback.JobPosition;
                    dto.Feedback = expertFeedback.Feedback;
                }

                dtos.Add(dto);
            }

            return dtos;
        }

        #endregion
    }
}
