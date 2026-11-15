using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Protection
{
    public class AcceptProtectionInviteEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{id}/protection/invite/accept", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Подтвердить участие в защите проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class AcceptProtectionInviteRequest
        {
            public bool? Accepted { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] AcceptProtectionInviteRequest requestDTO,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO("Ведомость проекта уже закрыта"));
            }

            if (!requestDTO.Accepted.HasValue || !requestDTO.Accepted.Value)
            {
                return Results.BadRequest(new FailureDTO("Некорректный запрос"));
            }

            var invite = await dbContext.ProjectInstanceProtectionInvites
                .Where(x => x.InstanceId == id)
                .Where(x => x.InvitedUserId == user.Guid)
                .SingleOrDefaultAsync(cancellationToken);

            if (invite is null)
            {
                return Results.UnprocessableEntity(new FailureDTO("Вы не были приглашены на защиту этого проекта"));
            }

            invite.Accept();

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
