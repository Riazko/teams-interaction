using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Site.IndustryExperts
{
    internal class CreateIndustryExpertEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{instanceId}/project-result/industry-experts", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Создать отраслевого эксперта для сайта-визитки проекта")
                .WithTags("site")
                .Produces(StatusCodes.Status204NoContent);
        }

        private const int MAX_STRING_LENGTH = 250;

        private class CreateIndustryExpertRequest
        {
            public string? Fullname { get; set; }
            public string? OrganizationName { get; set; }
            public string? Position { get; set; }
            public string? Feedback { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromBody] CreateIndustryExpertRequest requestDTO,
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

            if (!projectInstance.HasPermissionToCreateIndustryExpert(user))
            {
                return Results.Forbid();
            }

            dbContext.ProjectInstanceResultExperts.Add(new ProjectInstanceResultExpertEntity()
            {
                Id = Guid.NewGuid(),
                InstanceId = instanceId,
                Fullname = requestDTO.Fullname,
                OrganizationName = requestDTO.OrganizationName,
                Position = requestDTO.Position,
                Feedback = requestDTO.Feedback,
            });

            await dbContext.SaveChangesAsync(cancellationToken);
            await eventBus.PublishAsync(new ProjectInstanceResultChanged(projectInstance.Id.Value), cancellationToken);

            return Results.NoContent();
        }
    }
}
