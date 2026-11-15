namespace TeamProject.Infrastructure.ElasticSearch
{
    /// <summary>
    /// Настройки подключения к серверу ElasticSearch
    /// </summary>
    public interface IElasticSettings
    {
        string BaseUrl { get; }

        string Username { get; }

        string Password { get; }
    }
}
