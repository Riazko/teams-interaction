using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Services.InstanceServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Feedbacks
{
    public class GetExternalScoresEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/scores/external", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить оценки проекта от заказчика и экспертов")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status200OK, typeof(GetExternalScoresResponse));
        }

        private static async Task<IResult> HandleAsync(
           [FromRoute] InstanceId instanceId,
           IAuthenticatedUser user,
           TeamProjectDbContext dbContext,
           IUsersModule usersModule,
           [FromServices] GetAverageExternalScoreService getAverageExternalScoreService,
           CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var canView = user.IsReader || projectInstance.HasPermissionToView(user);

            if (!canView)
            {
                return Results.Forbid();
            }

            var feedbacksForProject = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .ToListAsync(cancellationToken);

            var userIds = projectInstance.Experts
                .Select(x => new UserGuid(x.PersonId))
                .Distinct();

            var customerFeedback = feedbacksForProject
                .Where(x => x.RoleId == UserRoleInProject.Customer)
                .SingleOrDefault();

            var expertFeedbacks = feedbacksForProject
                .Where(x => x.RoleId == UserRoleInProject.Expert)
                .Where(x => userIds.Contains(x.CreatorId));

            var customerScore = feedbacksForProject.FirstOrDefault(x => x.RoleId == UserRoleInProject.Customer)?.Score;
            var customerAuthorDto = new AuthorDto("Заказчик", projectInstance.Project.CustomerPersonName!, projectInstance.Project.CustomerOrganizationTitle.Value);

            var externalScores = new List<ExternalScoreDto>()
            {
                new(customerAuthorDto, customerScore),
            };

            var expertScores = new List<ExternalScoreDto>();

            foreach (var expert in projectInstance.Experts)
            {
                var person = await usersModule.GetPersonByGuidAsync(new UserGuid(expert.PersonId), cancellationToken);

                if (person is not null)
                {
                    var authorDto = new AuthorDto("Эксперт", person.FullName, expert.OrganizationName);

                    var score = expertFeedbacks.FirstOrDefault(x => x.CreatorId.Value == expert.PersonId)?.Score;

                    expertScores.Add(new ExternalScoreDto(authorDto, score));
                }
            }

            externalScores.AddRange(expertScores.OrderBy(x => x.Author.PersonName));

            var averageScore = await getAverageExternalScoreService.CalculateAverageExternalScoreAsync(projectInstance, cancellationToken);

            return Results.Ok(new GetExternalScoresResponse(externalScores, averageScore));
        }

        private record AuthorDto(string Role, string PersonName, string? Organization);
        private record ExternalScoreDto(AuthorDto Author, int? Score);
        private record GetExternalScoresResponse(IEnumerable<ExternalScoreDto> Feedbacks, int? AverageScore);
    }
}
