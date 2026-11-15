using ElasticSearchDSL.Models;
using System.Text.Json;

namespace ElasticSearchDSL
{
    public class ESQueryResultParser
    {
        public static SearchResponse<T> ParseSearchResponse<T>(string json, Func<JsonElement, T> parser)
        {
            using JsonDocument document = JsonDocument.Parse(json);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException("Invalid JSON format");
            }

            var took = document.RootElement.GetProperty("took").GetInt32();
            var timedOut = document.RootElement.GetProperty("timed_out").GetBoolean();
            var jsonHits = document.RootElement.GetProperty("hits");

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
