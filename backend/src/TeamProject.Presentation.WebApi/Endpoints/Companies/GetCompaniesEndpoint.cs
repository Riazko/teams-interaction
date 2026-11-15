using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Modules.Companies.Contract;
using TeamProject.Modules.Companies.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Companies
{
    internal class GetCompaniesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/companies", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Поиск организаций")
                .WithTags("companies")
                .Produces(StatusCodes.Status200OK, typeof(Paginated<CompanyDetails>));
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery] string? search,
            [FromQuery] int? page,
            [FromQuery] int? size,
            ICompaniesModule companiesModule,
            CancellationToken cancellationToken)
        {
            var pagination = new Pagination(page ?? 1, size ?? 10);
            var searchResult = await companiesModule.FindCompaniesAsync(search ?? string.Empty, pagination, cancellationToken);

            return Results.Ok(searchResult);
        }
    }
}
