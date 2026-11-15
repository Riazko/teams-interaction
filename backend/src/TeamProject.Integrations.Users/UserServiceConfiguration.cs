namespace TeamProject.Integrations.Users
{
    public class UserServiceConfiguration
    {
        private string? baseUrl;
        private string? username;
        private string? password;

        internal string GetBaseUrl() => baseUrl ?? throw new UserServiceException("User service baseUrl is not set");
        internal string GetUsername() => username ?? throw new UserServiceException("User service username is not set");
        internal string GetPassword() => password ?? throw new UserServiceException("User service password is not set");

        public void SetBaseUrl(string baseUrl)
        {
            this.baseUrl = baseUrl;
        }

        public void UseBasicAuth(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        private string? teacherServiceBaseUrl;

        internal string GetTeacherServiceBaseUrl() => teacherServiceBaseUrl ?? throw new UserServiceException("Teacher service baseUrl is not set");

        public void SetTeacherServiceBaseUrl(string baseUrl)
        {
            teacherServiceBaseUrl = baseUrl;
        }
    }
}
