namespace TeamProject.Integrations.LKP
{
    public class PartnerServiceConfiguration
    {
        private string? baseUrl;
        private string? username;
        private string? password;

        internal string GetBaseUrl() => baseUrl ?? throw new PartnerServiceException("Partner service baseUrl is not set");
        internal string GetUsername() => username ?? throw new PartnerServiceException("Partner service username is not set");
        internal string GetPassword() => password ?? throw new PartnerServiceException("Partner service username is not set");

        public void SetBaseUrl(string baseUrl)
        {
            this.baseUrl = baseUrl;
        }

        public void UseBasicAuth(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
    }
}
