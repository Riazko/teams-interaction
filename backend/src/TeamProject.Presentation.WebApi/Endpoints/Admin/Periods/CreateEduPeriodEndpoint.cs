using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Periods.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Periods
{
    internal class CreateEduPeriodEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/periods", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Создать период")
                .WithTags("periods")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status403Forbidden);
        }

        private record CreateEduPeriodRequestDTO(EduYear? EduYear, EduTerm? EduTerm);

        private static async Task<IResult> HandleAsync(
            [FromBody] CreateEduPeriodRequestDTO requestDTO,
            IGrainFactory grainFactory,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            if (requestDTO.EduYear is null || requestDTO.EduTerm is null)
            {
                return Results.BadRequest(new { Message = ErrorMessage.INVALID_REQUEST_DATA });
            }

            await grainFactory.GetGrain<IPeriodsGrain>(Guid.Empty).CreateAsync(requestDTO.EduYear, requestDTO.EduTerm, cancellationToken);

            return Results.NoContent();
        }
    }
}
