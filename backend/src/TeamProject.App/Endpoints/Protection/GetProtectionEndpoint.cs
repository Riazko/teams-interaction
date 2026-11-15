using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Protection
{
    public class GetProtectionEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{id}/protection", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить сведения о защите проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            IAuthenticatedUser user,
            TeamProjectDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var protection = projectInstance.GetProtection();

            if (!await protection.ExistsAsync(cancellationToken))
            {
                return Results.NotFound(new FailureDTO("Защита проекта еще не назначена"));
            }

            var isEditableByCurrentUser = !projectInstance.Completed && projectInstance.HasPermissionToSaveProjectProtection(user);

            var author = await protection.GetCreatorAsync(cancellationToken);

            var invites = await dbContext.ProjectInstanceProtectionInvites
                .AsNoTracking()
                .Where(x => x.InstanceId == id)
                .ToListAsync(cancellationToken);

            var invitesDTO = await Task.WhenAll(invites.Select(async invite =>
            {
                var invitedUser = await invite.GetInvitedPersonAsync(cancellationToken);

                var role = invite.InvitedUserRoleId switch
                {
                    UserRoleInProject.Customer => "customer",
                    UserRoleInProject.Expert => "expert",
                    UserRoleInProject.Curator => "curator",
                    UserRoleInProject.ProgramHead => "rop",
                    UserRoleInProject.Student => "student",
                    _ => null,
                };

                string status;

                if (invite.AcceptedAt.HasValue)
                {
                    status = "accepted";
                }
                else if (invite.SentAt.HasValue)
                {
                    status = "sent";
                }
                else
                {
                    status = "prepared";
                }

                return new ProtectionInviteDTO(invitedUser.FullName, role, status);
            }));

            //var dto = new GetProtectionResponse(protection.Date, protection.BeginTime, protection.EndTime)
            var protectionDetails = await protection.GetDetailsAsync(cancellationToken);

            var dto = new GetProtectionResponse(protectionDetails.Date, protectionDetails.TimeRange.Beginning, protectionDetails.TimeRange.Ending)
            {
                Description = protectionDetails.Comment,
                Location = protectionDetails.Location,
                Online = protectionDetails.Online,
                AuthorName = author?.FullName,
                IsEditable = isEditableByCurrentUser,
                Invites = invitesDTO,
            };

            return Results.Ok(dto);
        }

        private record GetProtectionResponse(DateOnly Date, TimeOnly BeginTime, TimeOnly EndTime)
        {
            public string? Description { get; set; }
            public string? Location { get; set; }
            public bool Online { get; set; }
            public string? AuthorName { get; set; }
            public bool IsEditable { get; set; }
            public IEnumerable<ProtectionInviteDTO> Invites { get; set; } = null!;
        }

        private record ProtectionInviteDTO(string Fullname, string? Role, string Status);
    }
}
