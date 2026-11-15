using TeamProject.Collections.Querying.Models;

namespace TeamProject.Collections.Querying.Parsing
{
    public static class SortingParser
    {
        public static List<SortByField> Parse(string orderByQuery)
        {
            var result = new List<SortByField>();

            if (string.IsNullOrWhiteSpace(orderByQuery))
            {
                return result;
            }

            // Разбиваем строку по запятым: "createdAt desc, price asc"
            var parts = orderByQuery.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var chunks = part.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (chunks.Length == 0)
                {
                    continue;
                }

                bool isDesc = chunks.Length > 1 && chunks[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

                result.Add(new SortByField(chunks[0], isDesc));
            }

            return result;
        }
    }
}
