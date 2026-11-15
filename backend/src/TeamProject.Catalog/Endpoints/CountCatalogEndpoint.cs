using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Grains.Catalog;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Shared;

namespace TeamProject.Catalog.Endpoints
{
    internal class CountCatalogEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/catalog/total", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить количество экземпляров проектов в заданном семестре")
                .WithTags("catalog")
                .Produces(StatusCodes.Status200OK, typeof(CountCatalogResponse));
        }

        private record CountCatalogResponse(long Amount);

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "year")] int eduYear,
            [FromQuery(Name = "semester")] int eduTerm,
            IAuthenticatedUser user,
            IGrainFactory grainFactory,
            CancellationToken cancellationToken)
        {
            var eduPeriod = new EduPeriod(new EduYear(eduYear), new EduTerm(eduTerm));
            var query = new CountCatalogQuery(eduPeriod, user.IsReader ? null : user.Guid);

            var catalogGrain = grainFactory.GetGrain<ICatalogGrain>(Guid.Empty);

            var count = await catalogGrain.CountAsync(query, cancellationToken);

            return Results.Ok(new CountCatalogResponse(count));
        }
    }
}
