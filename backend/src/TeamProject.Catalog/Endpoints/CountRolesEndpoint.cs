using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Grains.Catalog;
using TeamProject.Catalog.Helpers;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Catalog.Endpoints
{
    internal class CountRolesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/catalog/user-roles/count", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить количество людей, сгруппированных по их роли в проекте")
                .WithTags("catalog")
                .Produces(StatusCodes.Status200OK, typeof(CountRolesResponse));
        }

        private record CountRolesResponse(int NumberOfCurators, int NumberOfStudents);

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "year")] EduYear eduYear,
            [FromQuery(Name = "semester")] EduTerm eduTerm,
            [FromQuery(Name = "status")] string? projectInstanceStatus,
            [FromQuery(Name = "members")] string? numberOfStudents,
            [FromQuery(Name = "iterations")] string? numberOfIterations,
            [FromQuery(Name = "without-curator")] string? hasNoCurator,
            [FromQuery(Name = "external-curator")] string? hasExternalCurator,
            [FromQuery(Name = "i-am-a-curator")] string? iAmACurator,
            [FromQuery(Name = "programs")] string? programIds,
            [FromQuery(Name = "search")] string? searchQuery,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            IGrainFactory grainFactory,
            CancellationToken cancellationToken)
        {
            if (!user.IsReader)
            {
                return Results.Forbid();
            }

            string? curatorFullNameFilter = null;

            if (RequestParser.ParseBooleanFilter(iAmACurator))
            {
                var person = await usersModule
                    .GetPerson(user.Guid)
                    .GetDetailsAsync(cancellationToken);

                curatorFullNameFilter = person.FullName;
            }

            var eduPeriod = new EduPeriod(eduYear, eduTerm);
            var query = new CountRolesQuery(eduPeriod, RequestParser.ParseStatus(projectInstanceStatus))
            {
                NumberOfIterations = RequestParser.ParseNumberOfIterations(numberOfIterations),
                NumberOfStudents = RequestParser.ParseNumberOfStudents(numberOfStudents),
                OnlyWithExternalCurator = RequestParser.ParseBooleanFilter(hasExternalCurator),
                OnlyWithoutCurator = RequestParser.ParseBooleanFilter(hasNoCurator),
                CuratorFullName = curatorFullNameFilter,
                ProgramIds = RequestParser.ParseProgramIds(programIds),
                SearchQuery = searchQuery,
            };

            var catalogGrain = grainFactory.GetGrain<ICatalogGrain>(Guid.Empty);

            var rolesCount = await catalogGrain.CountRolesAsync(query, cancellationToken);

            return Results.Ok(new CountRolesResponse(rolesCount.NumberOfCurators, rolesCount.NumberOfStudents));
        }
    }
}
