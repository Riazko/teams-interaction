using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Admin
{
    public class GetInstanceAggregateEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/project-instances/{id}", HandleAsync)
                .RequireAuthorization()
                .WithTags("project-instances");
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var entity = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            return Results.Ok(entity);
        }
    }
}
