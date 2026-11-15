using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Periods.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Filters
{
    public class GetPeriodFilterOptionsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/filters/periods", HandleAsync)
                .AllowAnonymous()
                .WithSummary("Допустимые значения для фильтра по периоду")
                .WithTags("export")
                .Produces(StatusCodes.Status200OK, typeof(EduPeriodsDTO));
        }

        private record EduPeriodDTO(EduYear Year, EduTerm Term);
        private record EduPeriodsDTO(IEnumerable<EduPeriodDTO> Periods, EduPeriodDTO Current);

        private static async Task<IResult> HandleAsync(
            IGrainFactory grainFactory,
            CancellationToken cancellationToken)
        {
            var grain = grainFactory.GetGrain<IPeriodsGrain>(Guid.Empty);

            var periods = await grain.GetAvailablePeriodsAsync(cancellationToken);
            var current = await grain.GetCurrentPeriodAsync(cancellationToken);

            var responseDto = new EduPeriodsDTO(
                periods.Select(x => new EduPeriodDTO(x.Year, x.Term)),
                new EduPeriodDTO(current.Year, current.Term));

            return Results.Ok(responseDto);
        }
    }
}
