using Microsoft.Extensions.Logging;
using TeamProject.Modules.Teachers.Contract;
using TeamProject.Modules.Teachers.Contract.Models;

namespace TeamProject.Modules.Teachers
{
    public class TeacherGrain(
        TeacherServiceConnectionSettings connectionSettings,
        IHttpClientFactory httpClientFactory,
        ILogger<TeacherGrain> logger) : Grain, ITeacherGrain
    {
        private static readonly TimeSpan LIFETIME = new(0, 10, 0); // время существования Grain-а в памяти (то есть, срок кэширования данных)

        private Task<Teacher>? loadingTask;
        private Teacher? teacher;

        public override Task OnActivateAsync(CancellationToken cancellationToken)
        {
            loadingTask = LoadAsync(cancellationToken);

            DelayDeactivation(LIFETIME);

            return base.OnActivateAsync(cancellationToken);
        }

        public async Task<Teacher> GetAsync(CancellationToken cancellationToken = default)
        {
            if (teacher is not null)
            {
                return teacher;
            }

            if (loadingTask is not null)
            {
                try
                {
                    teacher = await loadingTask;

                    if (teacher is not null)
                    {
                        return teacher;
                    }
                }
                catch
                {
                    // игнорируем, в конце метода будет брошено исключение
                }
            }

            throw new ApplicationException($"Данные о преподавателе [{this.GetPrimaryKeyString()}] отсутствуют");
        }

        private async Task<Teacher> LoadAsync(CancellationToken cancellationToken = default)
        {
            var teacherKey = this.GetPrimaryKeyString();

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{connectionSettings.BaseUrl}/mrd/mvc/api/teacher/person/{teacherKey}");

            httpRequest.Headers.Add("Accept", "application/json");
            httpRequest.Headers.Add("Authorization", $"Basic {connectionSettings.BasicAuthHeaderValue}");

            try
            {
                using var httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

                httpResponse.EnsureSuccessStatusCode();

                using var stream = await httpResponse.Content.ReadAsStreamAsync(cancellationToken);

                var teacher = await TeacherJsonParser.Parse(stream);

                return teacher;
            }
            catch
            {
                logger.LogError("При получении данных преподавателя [{tkey}] из РУНП произошла ошибка", teacherKey);
            }

            throw new ApplicationException($"При получении данных преподавателя [{teacherKey}] из РУНП произошла ошибка");
        }
    }
}
