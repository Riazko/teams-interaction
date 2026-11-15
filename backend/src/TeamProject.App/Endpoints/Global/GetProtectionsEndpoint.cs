using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Services.InstanceServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Global
{
    public class GetProtectionsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/protections", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Сведения о защитах проектов")
                .WithTags("protections")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "status")] string? status,
            [FromQuery(Name = "edu_year")] EduYear? eduYear,
            [FromQuery(Name = "edu_term")] EduTerm? eduTerm,
            [FromQuery(Name = "has_protection")] bool[] hasProtection,
            [FromQuery(Name = "has_feedback")] bool[] hasFeedback,
            [FromQuery(Name = "has_urfu_feedback")] bool[] hasUrfuFeedback,
            [FromQuery(Name = "has_partner_feedback")] bool[] hasPartnerFeedback,
            [FromQuery(Name = "program_id")] int[] programIntIds,
            [FromQuery(Name = "company_id")] Guid[] companyGuidIds,
            [FromQuery] string? search,
            [FromQuery(Name = "page")] int? pageNum,
            [FromQuery(Name = "size")] int? pageSize,
            TeamProjectDbContext dbContext,
            [FromServices] GetAverageExternalScoreService getAverageExternalScoreService,
            IAuthenticatedUser user,
            ILogger<GetProtectionsEndpoint> logger,
            CancellationToken cancellationToken)
        {
            var take = pageSize ?? 10;
            var skip = ((pageNum ?? 1) - 1) * take;

            var subquery = dbContext.PrepareInstancesQuery(asReadOnly: true);

            if (status == "active")
            {
                subquery = subquery.Where(x => x.Completed == false);
            }
            else if (status == "closed")
            {
                subquery = subquery.Where(x => x.Completed == true);
            }

            if (eduYear is not null)
            {
                subquery = subquery.Where(x => x.Project.EduYear == eduYear);

                if (eduTerm is not null)
                {
                    subquery = subquery.Where(x => x.Project.EduTerm == eduTerm);
                }
            }

            if (!user.IsReader)
            {
                subquery = subquery
                    .Where(x =>
                        x.Project.CustomerUserGuid == user.Guid ||
                        x.Project.ExternalCuratorId == user.Guid ||
                        x.Experts.Any(expert => expert.PersonId == user.Guid.Value) ||
                        x.Subgroups.Any(sg => sg.CuratorId == user.Guid) ||
                        x.Project.ThematicGroups.Any(tg => (tg.Program.ManagerId == user.Guid))
                    );
            }

            var query = subquery
                .Where(x => dbContext.Participants.Any(participant => participant.InstanceId == x.Id))
                .GroupJoin(dbContext.ProjectInstanceProtections, x => x.Id, x => x.InstanceId, (instance, protections) => new
                {
                    ProjectInstance = instance,
                    Protections = protections,
                })
                .SelectMany(joined => joined.Protections.DefaultIfEmpty(), (joined, protection) => new
                {
                    joined.ProjectInstance,
                    Protection = protection,
                })
                .GroupJoin(dbContext.ProjectInstanceProtectionFeedbacks, x => x.ProjectInstance.Id, x => x.InstanceId, (joined, feedbacks) => new
                {
                    joined.ProjectInstance,
                    joined.Protection,
                    Feedbacks = feedbacks,
                })
                .Select(x => new
                {
                    x.ProjectInstance,
                    x.Protection,
                    HasOwnFeedback = x.Feedbacks.Any(feedback => feedback.CreatorId == user.Guid),
                    HasUrfuFeedback = x.Feedbacks.Any(feedback => !feedback.IsPartner),
                    HasPartnerFeedback = x.Feedbacks.Any(feedback => feedback.IsPartner),

                    Ordering2 = x.Protection != null ? DateOnly.FromDateTime(DateTime.UtcNow) < x.Protection.Date.AddDays(5) ? x.Protection.Date : DateOnly.MaxValue : DateOnly.MaxValue,
                });

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => EF.Functions.ILike(x.ProjectInstance.Project.Title, $"%{search}%") || EF.Functions.ILike(x.ProjectInstance.Project.CustomerPersonName, $"%{search}%"));
            }

            if (0 < programIntIds.Length)
            {
                var programIds = programIntIds.Select(x => new ProgramId(x));
                query = query.Where(x => x.ProjectInstance.Project.ThematicGroups.Any(tg => programIds.Contains(tg.ProgramId)));
            }

            if (0 < companyGuidIds.Length)
            {
                var companyIds = companyGuidIds.Select(x => new OrganizationId(x));

                query = query.Where(x => companyIds.Contains(x.ProjectInstance.Project.CustomerOrganizationId) || companyIds.Any(companyId => x.ProjectInstance.Experts.Any(expert => expert.OrganizationId == companyId)));
            }

            if (hasFeedback.Length == 1)
            {
                query = query.Where(x => x.HasOwnFeedback == hasFeedback.Single());
            }

            if (hasUrfuFeedback.Length == 1)
            {
                query = query.Where(x => x.HasUrfuFeedback == hasUrfuFeedback.Single());
            }

            if (hasPartnerFeedback.Length == 1)
            {
                query = query.Where(x => x.HasPartnerFeedback == hasPartnerFeedback.Single());
            }

            if (hasProtection.Length == 1)
            {
                if (hasProtection.Single())
                {
                    query = query.Where(x => x.Protection != null);
                }
                else
                {
                    query = query.Where(x => x.Protection == null);
                }
            }

            var total = await query.CountAsync(cancellationToken);

            var rows = await query
                .OrderBy(x => x.HasOwnFeedback ? 1 : 0)
                .ThenBy(x => x.Ordering2)
                .ThenBy(x => x.ProjectInstance.Project.Title)
                .ThenBy(x => x.ProjectInstance.Number)
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);

            List<ProtectionDTO> items = [];

            foreach (var row in rows)
            {
                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(row.ProjectInstance.Id, cancellationToken);

                if (projectInstance is null)
                {
                    continue;
                }

                string? curatorName = null;

                if (projectInstance.ThematicGroups.Main.CuratorId is not null)
                {
                    curatorName = (await projectInstance.ThematicGroups.Main.GetCuratorAsync(cancellationToken)).FullName;
                }

                List<EduProgramDTO> eduPrograms = [];

                var mainProgram = projectInstance.ThematicGroups.Main.Program;

                if (mainProgram is not null)
                {
                    eduPrograms.Add(new EduProgramDTO(mainProgram.Id.Value, mainProgram.Code.ToString(), mainProgram.Title));
                }

                foreach (var tg in projectInstance.ThematicGroups.Additional)
                {
                    eduPrograms.Add(new EduProgramDTO(tg.Program.Id.Value, tg.Program.Code.ToString(), tg.Program.Title));
                }

                var isCustomer = projectInstance.IsUserTheCustomer(user.Guid);
                var isExpert = projectInstance.IsUserAnExpert(user.Guid);

                var getStudentsTask = projectInstance.GetParticipants().Select(async student =>
                {
                    var person = await student.GetPersonAsync(cancellationToken);

                    return new StudentDTO(student.StudentId.ToString(), person.FullName, student.Role);
                });

                items.Add(new ProtectionDTO()
                {
                    ProjectInstanceId = projectInstance.Id.Value,
                    ProjectTitle = projectInstance.Project.Title,
                    ProjectInstanceNumber = projectInstance.Number.Value,
                    HasScore = row.HasOwnFeedback,
                    HasProtection = row.Protection is not null,
                    ProtectionDate = row.Protection?.Date,
                    ProtectionTimeRange = row.Protection is not null ? new TimeRange(row.Protection.BeginTime, row.Protection.EndTime) : null,
                    CuratorName = curatorName,
                    CustomerName = projectInstance.Project.CustomerPersonName,
                    CustomerOrgTitle = projectInstance.Project.CustomerOrganizationTitle.Value,
                    EduPrograms = eduPrograms,
                    Students = await Task.WhenAll(getStudentsTask),

                    // Следующие ниже поля добавлены 15.06.2026
                    ExternalScore = await getAverageExternalScoreService.CalculateAverageExternalScoreAsync(projectInstance, cancellationToken),
                    ExpertsScore = projectInstance.ExpertsScore,
                    YouCanGiveFeedback = isCustomer || isExpert,
                    YouHaveGivenFeedback = row.HasOwnFeedback,
                    PartnerFeedbacksExist = row.HasPartnerFeedback,
                    UrfuFeedbacksExist = row.HasUrfuFeedback,
                    YouAreTheCustomer = isCustomer,
                    YouAreAnExpert = isExpert,
                    YouAreTheInternalCustomer = isCustomer && projectInstance.Project.CustomerOrganizationTitle.IsURFU,

                    Completed = projectInstance.Completed,
                });
            }

            return Results.Ok(new Shared.DTO.Outgoing.Paginated<ProtectionDTO>(items, total));
        }

        private class ProtectionDTO
        {
            public Guid ProjectInstanceId { get; init; }
            public string ProjectTitle { get; init; } = null!;
            public int ProjectInstanceNumber { get; init; }
            public bool HasScore { get; init; }
            public bool HasProtection { get; init; }
            public DateOnly? ProtectionDate { get; init; }
            public TimeRange? ProtectionTimeRange { get; init; }
            public string? CustomerOrgTitle { get; init; }
            public string? CustomerName { get; init; }
            public string? CuratorName { get; init; }
            public IEnumerable<StudentDTO> Students { get; init; } = null!;
            public IEnumerable<EduProgramDTO> EduPrograms { get; init; } = null!;

            // Следующие ниже поля добавлены 15.06.2026

            /// <summary>
            /// Усредненная оценка по отзывам
            /// </summary>
            public int? ExternalScore { get; init; }

            /// <summary>
            /// СОЭК
            /// </summary>
            public int? ExpertsScore { get; init; }

            /// <summary>
            /// Вы можете оставить обратную связь (отзыв, оценка) по проекту
            /// </summary>
            public bool YouCanGiveFeedback { get; init; }

            /// <summary>
            /// Вы дали обратную связь (отзыв, оценка) по проекту
            /// </summary>
            public bool YouHaveGivenFeedback { get; init; }

            /// <summary>
            /// Существуют отзывы партнеров
            /// </summary>
            public bool PartnerFeedbacksExist { get; init; }

            /// <summary>
            /// Существуют отзывы от УрФУ
            /// </summary>
            public bool UrfuFeedbacksExist { get; init; }

            public bool YouAreTheCustomer { get; init; }
            public bool YouAreAnExpert { get; init; }
            public bool YouAreTheInternalCustomer { get; init; }

            public bool Completed { get; init; }
        }

        private record StudentDTO(string Id, string Name, string? Role);
        private record EduProgramDTO(int Id, string Code, string Title);
    }
}
