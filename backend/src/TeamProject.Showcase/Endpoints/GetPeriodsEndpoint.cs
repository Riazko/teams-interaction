using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TeamProject.Shared;
using TeamProject.Showcase.Services;

namespace TeamProject.Showcase.Endpoints
{
    internal class GetPeriodsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/showcase/periods", HandleAsync)
                .AllowAnonymous()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<PeriodDTO>));
        }

        private record PeriodDTO(int EduYear, int EduTerm);

        private static async Task<IResult> HandleAsync(
                GetAvailableEduPeriodsService service,
                CancellationToken cancellationToken)
        {
            var result = await service.GetAvailableEduPeriodsAsync(cancellationToken);
            var dto = result.Select(x => new PeriodDTO(x.Year.GetValue(), x.Term.GetValue()));

            return Results.Ok(dto);
        }
    }
}
