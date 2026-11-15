using Microsoft.Extensions.Options;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Integrations.EduPrograms.Contract;
using TeamProject.Integrations.EduPrograms.Contract.Models;

namespace TeamProject.Integrations.EduPrograms
{
    internal class EduProgramService(IOptions<EduProgramServiceConfiguration> options, IHttpClientFactory httpClientFactory) : IEduProgramService
    {
        private readonly string serviceUrl = options.Value.GetBaseUrl();

        public async Task<IEnumerable<ProgramId>> GetActualEduProgramIdsAsync(CancellationToken cancellationToken = default)
        {
            var json = await LoadStringAsync($"{serviceUrl}/programs", cancellationToken);

            return EduProgramParser.ParseEduProgramIds(json);
        }

        public async Task<IEduProgram> GetEduProgramByIdAsync(ProgramId programId, CancellationToken cancellationToken = default)
        {
            var json = await LoadStringAsync($"{serviceUrl}/programs/{programId}", cancellationToken);

            return EduProgramParser.ParseEduProgram(json);
        }

        private async Task<string> LoadStringAsync(string url, CancellationToken cancellationToken)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new EduProgramServiceException($"Service returned HTTP {httpResponse.StatusCode} status code");
            }

            return await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        }
    }
}
