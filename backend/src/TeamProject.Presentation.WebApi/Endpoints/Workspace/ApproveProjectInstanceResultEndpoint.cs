using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace
{
    internal class ApproveProjectInstanceResultEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/project-result/publish", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Одобрить данные для сайта-визитки")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class SelectedShowcasesDTO
        {
            public bool? EducationalProgramShowcase { get; set; }
            public bool? DigitalChairShowcase { get; set; }
            public bool? UnivercityShowcase { get; set; }
            public bool? ExamplesShowcase { get; set; }
            public bool? ForStudentsShowcase { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] SelectedShowcasesDTO selectedShowcasesDTO,
            ICoreDbContext dbContext,
            IEventBus eventBus,
            IServiceBusClient serviceBusClient,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var isAdmin = user.IsAdmin;
            var isCurator = projectInstance.IsUserTheMainCurator(user.Guid);
            var isProgramHead = projectInstance.IsUserTheMainProgramHead(user.Guid);

            if (!isAdmin && !isCurator && !isProgramHead)
            {
                return Results.Forbid();
            }

            var aviability = projectInstance.IsItPossibleToApproveSite();

            if (!aviability)
            {
                return Results.UnprocessableEntity(new FailureDTO(aviability.Reasons[0]));
            }

            if (isCurator)
            {
                projectInstance.ApprovedByCurator = true;
            }

            if (isAdmin)
            {
                projectInstance.RecommendedByAdmin = true;

                projectInstance.SetShowcaseVisibility(ShowcaseType.EducationalProgramShowcase, selectedShowcasesDTO.EducationalProgramShowcase ?? false);
                projectInstance.SetShowcaseVisibility(ShowcaseType.DigitalChairShowcase, selectedShowcasesDTO.DigitalChairShowcase ?? false);
                projectInstance.SetShowcaseVisibility(ShowcaseType.UnivercityShowcase, selectedShowcasesDTO.UnivercityShowcase ?? false);
                projectInstance.SetShowcaseVisibility(ShowcaseType.ExamplesShowcase, selectedShowcasesDTO.ExamplesShowcase ?? false);
                projectInstance.SetShowcaseVisibility(ShowcaseType.ForStudentsShowcase, selectedShowcasesDTO.ForStudentsShowcase ?? false);
            }
            else if (isProgramHead)
            {
                projectInstance.RecommendedByProgramHead = true;

                projectInstance.SetShowcaseVisibility(ShowcaseType.EducationalProgramShowcase, selectedShowcasesDTO.EducationalProgramShowcase ?? false);
                projectInstance.SetShowcaseVisibility(ShowcaseType.ForStudentsShowcase, selectedShowcasesDTO.ForStudentsShowcase ?? false);
            }

            if (isProgramHead || isAdmin)
            {
                var alreadySent = projectInstance.SentToCustomer;

                projectInstance.SentToCustomer = true;
                projectInstance.SentToCustomerAt = DateOnly.FromDateTime(DateTime.Now);

                if (projectInstance.Project.CustomerOrganizationTitle.IsURFU)
                {
                    projectInstance.AutoPublish();
                }
                else if (!alreadySent)
                {
                    await serviceBusClient.SendProjectInstanceResultToCustomerForApprovalAsync(projectInstance.Id, projectInstance.ProjectId, projectInstance.Number, cancellationToken);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await eventBus.PublishAsync(new ProjectInstanceResultChanged(projectInstance.Id.Value), cancellationToken);

            return Results.NoContent();
        }
    }
}
