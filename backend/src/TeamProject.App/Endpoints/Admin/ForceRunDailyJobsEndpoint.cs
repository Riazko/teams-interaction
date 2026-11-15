using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.Events;
using TeamProject.Shared;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Admin
{
    public class ForceRunDailyJobsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/admin/jobs/daily/run", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private static async Task<IResult> HandleAsync(
            IEventBus eventBus,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            await eventBus.PublishAsync(new DailyTimerTriggeredEvent(), cancellationToken);

            return Results.NoContent();
        }
    }
}
