using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Protection
{
    public class GetFeedbackForStudentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{id}/protection/feedback/{studentId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить отзыв о студенте")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class GetFeedbackForStudentResponse
        {
            public int? Stars { get; set; }
            public string? Feedback { get; set; }
            public int EmploymentPotential { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromRoute] StudentId studentId,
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

            var feedback = await dbContext.ProjectInstanceFeedbacksForStudents
                .Where(x => x.InstanceId == id)
                .Where(x => x.CreatorId == user.Guid)
                .Where(x => x.StudentId == studentId)
                .SingleOrDefaultAsync(cancellationToken);

            var dto = new GetFeedbackForStudentResponse()
            {
                Stars = feedback?.Stars,
                Feedback = feedback?.Feedback,
                EmploymentPotential = feedback is not null ? (int)feedback.EmploymentPotential : 0,
            };

            return Results.Ok(dto);
        }
    }
}
