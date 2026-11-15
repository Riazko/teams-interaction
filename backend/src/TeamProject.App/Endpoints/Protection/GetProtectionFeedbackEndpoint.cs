using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Protection
{
    public class GetProtectionFeedbackEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{id}/protection/feedback", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить отзыв о защите проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class GetProtectionFeedbackResponse
        {
            public int? Score { get; set; }
            public int? Stars { get; set; }
            public string? Feedback { get; set; }
            public bool AllowToPublish { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var isCustomer = projectInstance.IsUserTheCustomer(user.Guid);
            var isExpert = projectInstance.IsUserAnExpert(user.Guid);

            var canView = isCustomer || isExpert;

            if (!canView)
            {
                return Results.Forbid();
            }

            var feedback = await dbContext.ProjectInstanceProtectionFeedbacks
                .Where(x => x.InstanceId == id)
                .Where(x => x.CreatorId == user.Guid)
                .SingleOrDefaultAsync(cancellationToken);

            var dto = new GetProtectionFeedbackResponse()
            {
                Score = feedback?.Score,
                Stars = feedback?.Stars,
                Feedback = feedback?.Feedback,
                AllowToPublish = feedback?.AllowToPublish ?? true,
            };

            return Results.Ok(dto);
        }
    }
}
