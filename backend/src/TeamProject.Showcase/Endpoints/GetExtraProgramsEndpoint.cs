using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TeamProject.Shared;
using TeamProject.Showcase.Services;

namespace TeamProject.Showcase.Endpoints
{
    internal class GetExtraProgramsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/showcase/extra-programs", HandleAsync)
                .AllowAnonymous()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<ExtraProgramDTO>));
        }

        private record ExtraProgramDTO(int Id, string Code, string Name);

        private static async Task<IResult> HandleAsync(
            GetExtraProgramsService service,
            CancellationToken cancellationToken)
        {
            var result = await service.GetExtraProgramsAsync(cancellationToken);
            var dto = result.Select(x => new ExtraProgramDTO(x.Id, x.Code, x.Name));

            return Results.Ok(dto);
        }
    }
}
