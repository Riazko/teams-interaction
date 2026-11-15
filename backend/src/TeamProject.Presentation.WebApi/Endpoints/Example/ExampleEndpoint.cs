using JsonRequestBody;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Example
{
    /// <summary>
    /// Тестовый эндпойнт для проверки кодогенерации парсеров тела запроса
    /// </summary>
    internal class ExampleEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/example", HandleAsync)
                .AllowAnonymous();
        }

        private static Task<IResult> HandleAsync([JsonBody] ExampleRequestDto requestDTO)
        {
            return Task.FromResult(Results.NoContent());
        }
    }
}
