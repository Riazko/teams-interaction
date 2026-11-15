using Microsoft.Extensions.Primitives;
using TeamProject.Collections.Querying.Abstractions;
using TeamProject.Collections.Querying.Models;
using TeamProject.Collections.Querying.Parsing;

namespace TeamProject.Collections.Querying
{
    public class GetCollectionQuery
    {
        private GetCollectionQuery() { }

        public IFilterNode? Filter { get; private set; }

        public List<SortByField> OrderBy { get; private set; } = [];

        public int Skip { get; private set; } = 0;

        public int Top { get; private set; } = 10;

        public string? Search { get; private set; }

        public static GetCollectionQuery Build(IDictionary<string, StringValues> httpRequestQueryDict)
        {
            var collectionRequestParams = new GetCollectionQuery();

            if (httpRequestQueryDict.TryGetValue("$filter", out var filterStrings))
            {
                var filterString = filterStrings.FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(filterString))
                {
                    collectionRequestParams.Filter = FilterParser.Parse(filterString);
                }
            }

            if (httpRequestQueryDict.TryGetValue("$search", out var searchStrings))
            {
                var searchString = filterStrings.FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    collectionRequestParams.Search = searchString;
                }
            }

            if (httpRequestQueryDict.TryGetValue("$orderBy", out var orderByStrings))
            {
                var orderByString = orderByStrings.FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(orderByString))
                {
                    collectionRequestParams.OrderBy = SortingParser.Parse(orderByString);
                }
            }

            if (int.TryParse(httpRequestQueryDict["$skip"], out var skip))
            {
                collectionRequestParams.Skip = skip;
            }

            if (int.TryParse(httpRequestQueryDict["$top"], out var top))
            {
                collectionRequestParams.Top = top;
            }

            return collectionRequestParams;
        }
    }
}
