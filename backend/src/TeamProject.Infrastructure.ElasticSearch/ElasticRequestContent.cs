using System.Net;
using System.Text.Json;

namespace TeamProject.Infrastructure.ElasticSearch
{
    internal class ElasticRequestContent(ElasticRequest request) : HttpContent
    {
        protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            await using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions
            {
                SkipValidation = true,
            });

            request.WriteJson(writer);

            await writer.FlushAsync();
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}
