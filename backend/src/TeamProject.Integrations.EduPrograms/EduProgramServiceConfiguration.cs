namespace TeamProject.Integrations.EduPrograms
{
    public class EduProgramServiceConfiguration
    {
        public EduProgramServiceConfiguration()
        {
        }

        private string? baseUrl;

        internal string GetBaseUrl() => baseUrl ?? throw new EduProgramServiceException("Educational program service baseUrl is not set");

        public void SetBaseUrl(string? baseUrl)
        {
            this.baseUrl = baseUrl;
        }
    }
}
