using System.Text.Json;

namespace TeamProject.Infrastructure.ElasticSearch
{
    public interface IElasticRequestWriter
    {
        Utf8JsonWriter JsonWriter { get; }
    }
}
