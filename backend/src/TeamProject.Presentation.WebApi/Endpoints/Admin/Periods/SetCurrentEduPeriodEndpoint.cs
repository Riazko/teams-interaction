using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Periods.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Periods
{
    internal class SetCurrentEduPeriodEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/periods/current", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Выбрать текущий период")
                .WithTags("periods")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status403Forbidden)
                .Produces(StatusCodes.Status404NotFound);
        }

        private record ChangeEduPeriodDTO(EduYear EduYear, EduTerm EduTerm);

        private static async Task<IResult> HandleAsync(
            [FromBody] ChangeEduPeriodDTO requestDTO,
            IGrainFactory grainFactory,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            await grainFactory.GetGrain<IPeriodsGrain>(Guid.Empty).SetCurrentAsync(requestDTO.EduYear, requestDTO.EduTerm, cancellationToken);

            return Results.NoContent();
        }
    }
}
