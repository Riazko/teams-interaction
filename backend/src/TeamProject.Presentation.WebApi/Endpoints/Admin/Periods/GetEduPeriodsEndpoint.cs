using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Periods.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Periods
{
    internal class GetEduPeriodsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/periods", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить список всех периодов")
                .WithTags("periods")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<EduPeriodDTO>));
        }

        private record EduPeriodDTO(EduYear EduYear, EduTerm EduTerm, bool IsDefault);

        private static async Task<IResult> HandleAsync(
            IGrainFactory grainFactory,
            CancellationToken cancellationToken)
        {
            var grain = grainFactory.GetGrain<IPeriodsGrain>(Guid.Empty);

            var periods = await grain.GetAvailablePeriodsAsync(cancellationToken);
            var current = await grain.GetCurrentPeriodAsync(cancellationToken);

            var dto = periods.Select(x => new EduPeriodDTO(x.Year, x.Term, x.Equals(current)));

            return Results.Ok(dto);
        }
    }
}
