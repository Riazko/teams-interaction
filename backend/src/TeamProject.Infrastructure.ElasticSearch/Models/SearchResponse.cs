namespace TeamProject.Infrastructure.ElasticSearch.Models
{
    public record SearchResponse<T>(int Took, bool TimedOut, SearchResponseHits<T> Hits);
}
