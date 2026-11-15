using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Participant
{
    internal class SetParticipantRoleEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/participants/{participantId}/role", HandleAsync)
                .RequireAuthorization()
                .WithTags("participants")
                .WithSummary("Назначить роль участнику проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record SetParticipantRoleRequest(string? Role);
        private record SetParticipantRoleResponse(string? Role);

        private static async Task<IResult> HandleAsync(
            [FromRoute] ParticipantId participantId,
            [FromBody] SetParticipantRoleRequest requestDTO,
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

            var availability = projectInstance.CanChangeParticipantRole(user);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            participant.SetRole(requestDTO.Role);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(new SetParticipantRoleResponse(participant.Role));
        }
    }
}
