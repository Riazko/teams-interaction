namespace ElasticSearchDSL.Models
{
    public record SearchResponseHitsHit<T>(string Id, string Index, T Source, float? Score);
}
