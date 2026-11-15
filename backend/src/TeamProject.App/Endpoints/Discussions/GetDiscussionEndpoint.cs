using Microsoft.AspNetCore.Mvc;
using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Discussions
{
    internal class GetDiscussionEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/discussion-messages", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Получить обсуждения")
                .WithTags("tasks")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetDiscussionResponseItem>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            IDiscussionMessageRepository discussionMessageRepository,
            IUsersModule usersModule,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var messages = await discussionMessageRepository.GetByInstanceId(instanceId, cancellationToken);

            var dto = await GetChildMessages(usersModule, null, user.Guid, messages, cancellationToken);

            return Results.Ok(dto);
        }

        private static async Task<List<GetDiscussionResponseItem>> GetChildMessages(
            IUsersModule usersModule,
            Guid? parentId,
            UserGuid userGuid,
            IEnumerable<DiscussionMessage> messages,
            CancellationToken cancellationToken = default)
        {
            var childMessages = messages.Where(msg => msg.ParentId == parentId);

            if (parentId is null)
            {
                childMessages = childMessages.OrderByDescending(msg => msg.CreatedAt);
            }
            else
            {
                childMessages = childMessages.OrderBy(msg => msg.CreatedAt);
            }

            var dtos = new List<GetDiscussionResponseItem>();

            foreach (var message in childMessages)
            {
                var person = await message.GetCreatorAsync(cancellationToken);

                if (person is not null)
                {
                    var userDto = new PersonDTO(person.Guid, person.FullName, person.AvatarUrl?.ToString());

                    var replies = await GetChildMessages(usersModule, message.Id, userGuid, messages, cancellationToken);

                    var dto = new GetDiscussionResponseItem(message.Id, message.CreatedAt, userDto, message.CreatorId == userGuid, message.Message, replies);

                    dtos.Add(dto);
                }
            }

            return dtos;
        }

        private record GetDiscussionResponseItem(Guid Id, DateTime CreatedAt, PersonDTO Author, bool IsThisMyComment, string Message, IEnumerable<GetDiscussionResponseItem> Replies);
    }
}
