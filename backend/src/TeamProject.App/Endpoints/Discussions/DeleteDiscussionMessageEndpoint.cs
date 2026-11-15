using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Discussions
{
    public class DeleteDiscussionMessageEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/discussion-messages/{messageId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("discussions");
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] Guid messageId,
            ICoreDbContext dbContext,
            IDiscussionMessageRepository discussionMessageRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var message = await discussionMessageRepository.GetByIdAsync(messageId, cancellationToken);

            if (message is null)
            {
                return Results.NotFound();
            }

            var instance = await dbContext.GetProjectInstanceByIdAsync(message.InstanceId, cancellationToken);

            if (instance is null)
            {
                return Results.NotFound();
            }

            var availability = instance.CanDeleteDiscussionMessage(user, message);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            await discussionMessageRepository.RemoveAsync(message, cancellationToken);

            return Results.NoContent();
        }
    }
}
