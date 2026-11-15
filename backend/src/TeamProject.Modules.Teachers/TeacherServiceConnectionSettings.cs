using System.Text;

namespace TeamProject.Modules.Teachers
{
    public class TeacherServiceConnectionSettings
    {
        private string? baseUrl  = null;
        private string? basicAuthHeaderValue = null;

        public string BaseUrl => baseUrl ?? throw new NullReferenceException();

        public string? BasicAuthHeaderValue => basicAuthHeaderValue;

        public void SetBaseUrl(string url)
        {
            baseUrl = url;
        }

        public void UseBasicAuth(string username, string password)
        {
            basicAuthHeaderValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        }
    }
}
