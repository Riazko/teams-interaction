using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Participant
{
    internal class SetParticipantCompetencyBasedRoleEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/participants/{participantId}/competency-based-role", HandleAsync)
                .RequireAuthorization()
                .WithTags("participants")
                .WithSummary("Назначить компетентностную роль участнику проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record SetParticipantCompetencyBasedRoleRequest(string? Role);
        private record SetParticipantCompetencyBasedRoleResponse(string? Role);

        private static async Task<IResult> HandleAsync(
            [FromRoute] ParticipantId participantId,
            [FromBody] SetParticipantCompetencyBasedRoleRequest requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByParticipantIdAsync(participantId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var participant = projectInstance.GetParticipantById(participantId);

            var availability = projectInstance.CanChangeParticipantCompetencyBasedRole(user, participant);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            var thematicGroupId = projectInstance.GetThematicGroupForParticipant(participantId);

            var availableRoles = projectInstance
                .Project
                .ThematicGroups
                .Single(x => x.Id == thematicGroupId)
                .CompetencyBasedRoles;

            var isNewRole = !availableRoles.Contains(requestDTO.Role);

            participant.SetCompetencyBasedRole(requestDTO.Role, isNewRole);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(new SetParticipantCompetencyBasedRoleResponse(participant.CompetencyBasedRole));
        }
    }
}
