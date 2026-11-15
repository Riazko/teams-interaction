using Microsoft.Extensions.Configuration;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace
{
    internal class DownloadProtocolEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/protocol", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Скачать протокол")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            IConfiguration configuration,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var rootPath = configuration["STORAGE_PATH"] ?? throw new InvalidConfigurationException(ErrorMessage.STORAGE_PATH_NOT_SET);

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null || projectInstance.Protocol is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToDownloadProtocol(user))
            {
                return Results.Forbid();
            }

            var filepath = projectInstance.Protocol.GetFilePath(rootPath);

            if (!File.Exists(filepath))
            {
                return Results.NotFound();
            }

            var fileContent = await File.ReadAllBytesAsync(filepath, cancellationToken);

            return Results.File(fileContent, "application/octet-stream", projectInstance.Protocol.Filename);
        }
    }
}
