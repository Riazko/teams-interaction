using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Site
{
    internal class SaveSitePrimaryDataEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{id}/project-result", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Сохранить основные данные для сайта-визитки")
                .Produces(StatusCodes.Status204NoContent);
        }

        public class SaveSitePrimaryDataRequest
        {
            /// <summary>Название проекта для итогов</summary>
            public string? ProjectTitle { get; set; }

            /// <summary>Цель проекта</summary>
            public string? ProjectGoal { get; set; }

            /// <summary>Результат проекта</summary>
            public string? ProjectResult { get; set; }

            /// <summary>Отзыв команды</summary>
            public string? TeamFeedback { get; set; }

            /// <summary>Отзыв куратора</summary>
            public string? CuratorFeedback { get; set; }

            /// <summary>Отзыв РОПа</summary>
            public string? ProgramHeadFeedback { get; set; }

            /// <summary>Отзыв админа</summary>
            public string? AdminFeedback { get; set; }

            /// <summary>Признак "Кандидат на витрину лучших проектов ОП"</summary>
            public bool? IsCandidateForPublishing { get; set; }
        }

        private const int MAX_PROJECT_GOAL_LENGTH = 1300;

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] SaveSitePrimaryDataRequest requestDTO,
            IEventBus eventBus,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(requestDTO.ProjectGoal) && MAX_PROJECT_GOAL_LENGTH < requestDTO.ProjectGoal.Length)
            {
                return Results.BadRequest(new FailureDTO($"Поле «Цель» должно содержать не более {MAX_PROJECT_GOAL_LENGTH} символов"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var isAdmin = user.IsAdmin;
            var isMainCurator = projectInstance.IsUserTheMainCurator(user.Guid);
            var isPrivilegedStudent = projectInstance.IsUserTheTeamLeader(user.Guid) || projectInstance.IsUserTheAdministrator(user.Guid);
            var isMainProgramHead = projectInstance.IsUserTheMainProgramHead(user.Guid);

            var canSave = user.IsAdmin || isPrivilegedStudent || isMainCurator || isMainProgramHead;

            if (!canSave)
            {
                return Results.Forbid();
            }

            if (string.IsNullOrEmpty(projectInstance.ProjectTitleForSite))
            {
                projectInstance.ProjectTitleForSite = projectInstance.Project.Title;
            }

            if (string.IsNullOrEmpty(projectInstance.ProjectGoalForSite))
            {
                projectInstance.ProjectGoalForSite = projectInstance.Project.Goal;
            }

            if (isAdmin || isMainCurator || isMainProgramHead)
            {
                if (!string.IsNullOrWhiteSpace(requestDTO.ProjectTitle))
                {
                    projectInstance.ProjectTitleForSite = requestDTO.ProjectTitle;
                }

                if (!string.IsNullOrWhiteSpace(requestDTO.ProjectGoal))
                {
                    projectInstance.ProjectGoalForSite = requestDTO.ProjectGoal;
                }

                projectInstance.CuratorFeedback = requestDTO.CuratorFeedback;

                if (isAdmin)
                {
                    projectInstance.AdminFeedback = requestDTO.AdminFeedback;
                }

                if (isAdmin || isMainProgramHead)
                {
                    projectInstance.ProgramHeadFeedback = requestDTO.ProgramHeadFeedback;
                }
            }

            projectInstance.ProjectResultForSite = requestDTO.ProjectResult;
            projectInstance.StudentsFeedback = requestDTO.TeamFeedback;

            if (isAdmin)
            {
                projectInstance.RecommendedByAdmin = requestDTO.IsCandidateForPublishing;
            }
            else if (isMainProgramHead)
            {
                projectInstance.RecommendedByProgramHead = requestDTO.IsCandidateForPublishing;
            }
            else if (isMainCurator)
            {
                projectInstance.RecommendedByCurator = requestDTO.IsCandidateForPublishing;
            }
            else if (isPrivilegedStudent)
            {
                projectInstance.RecommendedByStudents = requestDTO.IsCandidateForPublishing;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await eventBus.PublishAsync(new ProjectInstanceResultChanged(projectInstance.Id.Value), cancellationToken);

            return Results.NoContent();
        }
    }
}
