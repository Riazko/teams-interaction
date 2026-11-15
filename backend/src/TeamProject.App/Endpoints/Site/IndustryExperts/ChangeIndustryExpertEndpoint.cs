using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Site.IndustryExperts
{
    internal class ChangeIndustryExpertEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{instanceId}/project-result/industry-experts/{expertId}", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Редактировать данные отраслевого эксперта для сайта-визитки проекта")
                .WithTags("site")
                .Produces(StatusCodes.Status204NoContent);
        }

        private const int MAX_STRING_LENGTH = 250;

        private class ChangeIndustryExpertRequest
        {
            public string? Fullname { get; set; }
            public string? OrganizationName { get; set; }
            public string? Position { get; set; }
            public string? Feedback { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] Guid expertId,
            [FromBody] ChangeIndustryExpertRequest requestDTO,
            TeamProjectDbContext dbContext,
            IEventBus eventBus,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Fullname))
            {
                return Results.BadRequest(new FailureDTO("Не заполнены данные по ФИО отраслевого эксперта"));
            }

            if (MAX_STRING_LENGTH < requestDTO.Fullname.Length)
            {
                return Results.BadRequest(new FailureDTO($"ФИО отраслевого эксперта должно содержать не более {MAX_STRING_LENGTH} символов"));
            }

            if (string.IsNullOrEmpty(requestDTO.OrganizationName))
            {
                return Results.BadRequest(new FailureDTO("Не заполнены данные по организации отраслевого эксперта"));
            }

            if (string.IsNullOrEmpty(requestDTO.Position))
            {
                return Results.BadRequest(new FailureDTO("Не заполнены данные по должности отраслевого эксперта"));
            }

            if (MAX_STRING_LENGTH < requestDTO.Position.Length)
            {
                return Results.BadRequest(new FailureDTO($"Должность отраслевого эксперта должна содержать не более {MAX_STRING_LENGTH} символов"));
            }

            if (string.IsNullOrEmpty(requestDTO.Feedback))
            {
                return Results.BadRequest(new FailureDTO("Не заполнен отзыв отраслевого эксперта"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToChangeIndustryExpert(user))
            {
                return Results.Forbid();
            }

            var industryExpert = await dbContext.ProjectInstanceResultExperts
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.Id == expertId)
                .SingleOrDefaultAsync(cancellationToken);

            if (industryExpert is null)
            {
                return Results.NotFound();
            }

            industryExpert.Fullname = requestDTO.Fullname;
            industryExpert.OrganizationName = requestDTO.OrganizationName;
            industryExpert.Position = requestDTO.Position;
            industryExpert.Feedback = requestDTO.Feedback;

            await dbContext.SaveChangesAsync(cancellationToken);
            await eventBus.PublishAsync(new ProjectInstanceResultChanged(projectInstance.Id.Value), cancellationToken);

            return Results.NoContent();
        }
    }
}
