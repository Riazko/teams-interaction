using System.Text.Json;

namespace TeamProject.Infrastructure.ElasticSearch
{
    /// <summary>
    /// Запрос к ElasticSearch
    /// </summary>
    public abstract class ElasticRequest
    {
        public abstract void WriteJson(Utf8JsonWriter writer);
    }
}
