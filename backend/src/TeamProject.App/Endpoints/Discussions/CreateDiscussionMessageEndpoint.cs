using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Discussions
{
    public class CreateDiscussionMessageEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{instanceId}/discussion-messages", HandleAsync)
                .RequireAuthorization()
                .WithTags("discussions");
        }

        private class CreateDiscussionMessageRequest
        {
            public Guid? ParentMessageId { get; set; }
            public string? Message { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromBody] CreateDiscussionMessageRequest requestDTO,
            ICoreDbContext dbContext,
            IDiscussionMessageRepository discussionMessageRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Message))
            {
                return Results.BadRequest(new FailureDTO("Отсутствует текст сообщения"));
            }

            var instance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (instance is null)
            {
                return Results.NotFound();
            }

            var availability = instance.CanCreateDiscussionMessage(user);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            if (requestDTO.ParentMessageId.HasValue)
            {
                var parentMessage = await discussionMessageRepository.GetByIdAsync(requestDTO.ParentMessageId.Value, cancellationToken);

                if (parentMessage is null)
                {
                    return Results.NotFound();
                }
            }

            var newMessage = new DiscussionMessage(instanceId, requestDTO.ParentMessageId, user.Guid, requestDTO.Message);

            await discussionMessageRepository.AddAsync(newMessage, cancellationToken);

            return Results.NoContent();
        }
    }
}
