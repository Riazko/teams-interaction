using System.Text.Json;
using TeamProject.Infrastructure.ElasticSearch.Models;

namespace TeamProject.Infrastructure.ElasticSearch.Parsers
{
    internal static class SearchResponseParser
    {
        public static SearchResponse<T> ParseSearchResponse<T>(JsonDocument jsonDocument, Func<JsonElement, T> parser)
        {
            if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("Ожидался JSON объект");
            }

            var took = jsonDocument.RootElement.GetProperty("took").GetInt32();
            var timedOut = jsonDocument.RootElement.GetProperty("timed_out").GetBoolean();
            var jsonHits = jsonDocument.RootElement.GetProperty("hits");

            float? hitsMaxScore = null;

            if (jsonHits.TryGetProperty("max_score", out var jsonHitsMaxScore))
            {
                if (jsonHitsMaxScore.ValueKind == JsonValueKind.Number)
                {
                    if (jsonHitsMaxScore.TryGetSingle(out var floatHitsMaxScore))
                    {
                        hitsMaxScore = floatHitsMaxScore;
                    }
                }
            }

            var jsonHitsTotal = jsonHits.GetProperty("total");
            var jsonHitsHits = jsonHits.GetProperty("hits");

            var hitsHits = new List<SearchResponseHitsHit<T>>();

            foreach (var jsonHit in jsonHits.GetProperty("hits").EnumerateArray())
            {
                var id = jsonHit.GetProperty("_id").GetString()!;
                var index = jsonHit.GetProperty("_index").GetString()!;
                var source = parser.Invoke(jsonHit.GetProperty("_source"));
                float? score = null;

                if (jsonHit.TryGetProperty("_score", out var jsonHitScore))
                {
                    if (jsonHitScore.ValueKind == JsonValueKind.Number)
                    {
                        if (jsonHitScore.TryGetSingle(out var floatHitScore))
                        {
                            score = floatHitScore;
                        }
                    }
                }

                hitsHits.Add(new SearchResponseHitsHit<T>(id, index, source, score));
            }

            var hitsTotalValue = jsonHitsTotal.GetProperty("value").GetInt32();
            var hitsTotalRelation = jsonHitsTotal.GetProperty("relation").GetString()!;

            var hitsTotal = new SearchResponseHitsTotal(hitsTotalValue, hitsTotalRelation);

            var hits = new SearchResponseHits<T>(hitsHits, hitsTotal, hitsMaxScore);

            return new SearchResponse<T>(took, timedOut, hits);
        }
    }
}
