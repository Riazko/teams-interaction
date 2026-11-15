using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Shared;

namespace TeamProject.Showcase.Endpoints
{
    internal class GetShowcaseTypesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/showcase/types", HandleAsync)
                .AllowAnonymous()
                .WithTags("showcase")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<ShowcaseTypesDTO>));
        }

        private record ShowcaseTypesDTO(int Id, string Title);

        private static Task<IResult> HandleAsync()
        {
            var dtos = new List<ShowcaseTypesDTO>
            {
                new ((int)ShowcaseType.EducationalProgramShowcase, "Лучшие проекты образовательной программы"),
                new ((int)ShowcaseType.DigitalChairShowcase, "Лучшие проекты цифровой кафедры"),
                new ((int)ShowcaseType.UnivercityShowcase, "Лучшие проекты УрФУ"),
                new ((int)ShowcaseType.ExamplesShowcase, "Примеры лучших проектов"),
                new ((int)ShowcaseType.ForStudentsShowcase, "Витрина проектов для студентов"),
            };

            return Task.FromResult(Results.Ok(dtos));
        }
    }
}
