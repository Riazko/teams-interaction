namespace TeamProject.Infrastructure.ElasticSearch.Models
{
    public record SearchResponseHits<T>(IEnumerable<SearchResponseHitsHit<T>> Hits, SearchResponseHitsTotal Total, float? MaxScore);
}
