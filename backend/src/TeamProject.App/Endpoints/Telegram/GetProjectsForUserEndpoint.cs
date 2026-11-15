using Microsoft.AspNetCore.Mvc;
using TeamProject.Catalog.Contract;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Periods.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetProjectsForUserEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/users/{userId}/projects", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<UserProjectDTO>));
        }

        private record UserProjectDTO(Guid InstanceId, string Title, int InstanceNumber, string Role);

        private static async Task<IResult> HandleAsync(
            [FromRoute] UserGuid userId,
            IGrainFactory grainFactory,
            IUsersModule usersModule,
            ICatalogModule catalogModule,
            CancellationToken cancellationToken)
        {
            var grain = grainFactory.GetGrain<IPeriodsGrain>(Guid.Empty);

            var currentEduPeriod = await grain.GetCurrentPeriodAsync(cancellationToken);

            var user = await usersModule.GetPersonByGuidAsync(userId, cancellationToken);

            var searchResult = await catalogModule.GetUserProjectsAsync(currentEduPeriod, user.Guid, user.FullName, cancellationToken);

            return Results.Ok(searchResult.Select(x => new UserProjectDTO(x.InstanceId.Value, x.Title, x.InstanceNumber.Value, x.Role)));
        }
    }
}
