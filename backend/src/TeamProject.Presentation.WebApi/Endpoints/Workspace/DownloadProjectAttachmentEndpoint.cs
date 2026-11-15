using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Projects.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace
{
    internal class DownloadProjectAttachmentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/attachments/{attachmentId}/download", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces");
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] int attachmentId,
            IProjectsModuleAPI projectsModule,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var attachment = projectInstance.Project.Attachments
                .Where(att => att.Id == attachmentId)
                .SingleOrDefault();

            if (attachment is null)
            {
                return Results.NotFound();
            }

            try
            {
                var attachmentContent = await projectsModule.DownloadProjectAttachmentAsync(attachment.Id, cancellationToken);

                return Results.File(attachmentContent, "application/octet-stream", attachment.Name);
            }
            catch
            {
                return Results.NotFound();
            }
        }
    }
}
