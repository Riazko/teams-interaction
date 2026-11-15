namespace ElasticSearchDSL.Models
{
    public record SearchResponseHits<T>(IEnumerable<SearchResponseHitsHit<T>> Hits, SearchResponseHitsTotal Total, float? MaxScore);
}
