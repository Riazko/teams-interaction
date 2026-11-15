using System.Net.Http.Headers;
using System.Text;

namespace TeamProject.Shared
{
    public static class BasicAuthHeader
    {
        /// <summary>
        /// Добавить HTTP-заголовок Authorization со схемой Basic (по логину и паролю)
        /// </summary>
        /// <param name="httpRequestHeaders">Коллекция заголовков запроса</param>
        /// <param name="username">Логин</param>
        /// <param name="password">Пароль</param>
        public static void AddBasicAuthHeader(this HttpRequestHeaders httpRequestHeaders, string username, string password)
        {
            httpRequestHeaders.Add("Authorization", $"Basic {BuildHeaderValue(username, password)}");
        }

        public static string BuildHeaderValue(string username, string password)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        }
    }
}
