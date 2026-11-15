namespace TeamProject.Infrastructure.ElasticSearch.Context
{
    internal record HttpClientContext(HttpClient HttpClient, Dictionary<string, string> HttpHeaders, string BaseUrl);
}
