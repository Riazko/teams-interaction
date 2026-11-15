namespace TeamProject.Integrations.GitLab
{
    public class GitLabServiceConfiguration
    {
        public GitLabServiceConfiguration() { }

        private string? baseUrl;
        private string? authToken;

        internal string GetBaseUrl() => baseUrl ?? throw new GitLabServiceException("GitLab baseUrl is not set");
        internal string GetAuthToken() => authToken ?? throw new GitLabServiceException("GitLab auth token is not set");

        public void SetBaseUrl(string baseUrl)
        {
            this.baseUrl = baseUrl;
        }

        public void SetAuthToken(string authToken)
        {
            this.authToken = authToken;
        }
    }
}
