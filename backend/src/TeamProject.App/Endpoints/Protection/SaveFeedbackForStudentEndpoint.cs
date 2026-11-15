using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Protection
{
    public class SaveFeedbackForStudentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPatch("/api/v2/workspaces/{id}/protection/feedback/{studentId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить отзыв о студенте")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class SaveFeedbackForStudentRequest
        {
            public int? Stars { get; set; }
            public string? Feedback { get; set; }
            public int? EmploymentPotential { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromRoute] StudentId studentId,
            HttpRequest httpRequest,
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

            var canSave = isCustomer || isExpert;

            if (!canSave)
            {
                return Results.Forbid();
            }

            using var reader = new StreamReader(httpRequest.Body);
            var requestBody = await reader.ReadToEndAsync(cancellationToken);

            using JsonDocument requestJsonDoc = JsonDocument.Parse(requestBody);

            var feedback = await dbContext.ProjectInstanceFeedbacksForStudents
                .Where(x => x.InstanceId == id)
                .Where(x => x.CreatorId == user.Guid)
                .Where(x => x.StudentId == studentId)
                .SingleOrDefaultAsync(cancellationToken);

            if (feedback is null)
            {
                feedback = new ProjectInstanceFeedbackForStudent(id, user.Guid, studentId);

                dbContext.ProjectInstanceFeedbacksForStudents.Add(feedback);
            }

            if (requestJsonDoc.RootElement.TryGetProperty("stars", out var starsJsonElement))
            {
                if (starsJsonElement.TryGetInt32(out var stars))
                {
                    feedback.Stars = stars;
                }
            }

            if (requestJsonDoc.RootElement.TryGetProperty("feedback", out var feedbackJsonElement))
            {
                feedback.Feedback = feedbackJsonElement.GetString();
            }

            if (requestJsonDoc.RootElement.TryGetProperty("employmentPotential", out var employmentPotentialJsonElement))
            {
                if (employmentPotentialJsonElement.TryGetInt32(out var employmentPotential))
                {
                    feedback.EmploymentPotential = (EmploymentPotential)employmentPotential;
                }
            }

            feedback.AuthorRoleId = isCustomer ? UserRoleInProject.Customer : UserRoleInProject.Expert;

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
