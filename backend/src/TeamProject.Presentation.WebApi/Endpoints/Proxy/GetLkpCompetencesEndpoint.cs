using Microsoft.Extensions.Configuration;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Proxy
{
    internal class GetLkpCompetencesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/proxy/competences", HandleAsync)
                .RequireAuthorization()
                .WithTags("proxy")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            HttpRequest request,
            HttpResponse response,
            IAuthenticatedUser user,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
            CancellationToken cancellationToken)
        {
            var serviceUrl = configuration["LKP_EXPERTS_HOST"] ?? throw new Exception("LKP host is not set");
            var username = configuration["LKP_EXPERTS_USERNAME"] ?? string.Empty;
            var password = configuration["LKP_EXPERTS_PASSWORD"] ?? string.Empty;

            var qs = request.QueryString.ToUriComponent();

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{serviceUrl}/api/expertsBasic/competences{qs}");

            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                httpRequest.Headers.AddBasicAuthHeader(username, password);
            }

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception($"LKP competences returned HTTP {httpResponse.StatusCode} status code");
            }

            response.StatusCode = (int)httpResponse.StatusCode;

            foreach (var header in httpResponse.Headers)
            {
                response.Headers[header.Key] = header.Value.ToArray();
            }

            foreach (var header in httpResponse.Content.Headers)
            {
                response.Headers[header.Key] = header.Value.ToArray();
            }

            response.Headers.Remove("transfer-encoding");

            await httpResponse.Content.CopyToAsync(response.Body, cancellationToken);

            return Results.Ok();
        }
    }
}
