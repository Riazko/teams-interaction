using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.Events;
using TeamProject.Shared;
using TeamProject.Shared.EventBus;
using TeamProject.Showcase.Data;
using static TeamProject.Showcase.Contract.Models.ShowcaseSite;

namespace TeamProject.Showcase.Endpoints
{
    internal class UpdateShowcaseEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/showcase/update", HandleAsync)
                .RequireAuthorization()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<EduProgramDTO>));
        }

        private static async Task<IResult> HandleAsync(
            ShowcaseDbContext dbContext,
            IEventBus eventBus,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var ids = await dbContext.Showcase
                .AsNoTracking()
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            var tasks = ids.Select(id => eventBus.PublishAsync(new ShowcaseSiteUpdateRequested(id), cancellationToken));

            await Task.WhenAll(tasks);

            return Results.NoContent();
        }
    }
}
