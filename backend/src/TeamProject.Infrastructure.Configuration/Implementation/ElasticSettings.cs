using TeamProject.Infrastructure.ElasticSearch;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    internal class ElasticSettings : IElasticSettings
    {
        public string BaseUrl { get; set; } = null!;

        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;
    }
}
