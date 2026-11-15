using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TeamProject.Shared;
using TeamProject.Showcase.Services;

namespace TeamProject.Showcase.Endpoints
{
    internal class GetEduProgramsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/showcase/programs", HandleAsync)
                .AllowAnonymous()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<EduProgramDTO>));
        }

        private record EduProgramDTO(int Id, string Title);

        private static async Task<IResult> HandleAsync(
            GetProgramsService service,
            CancellationToken cancellationToken)
        {
            var result = await service.GetProgramsAsync(cancellationToken);
            var dto = result.Select(x => new EduProgramDTO(x.Id.Value, x.Title));

            return Results.Ok(dto);
        }
    }
}
