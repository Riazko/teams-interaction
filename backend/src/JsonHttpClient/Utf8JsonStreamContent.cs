using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace JsonHttpClient
{
    /// <summary>
    /// Тело HTTP-запроса в формате JSON без лишних выделений памяти в процессе создания
    /// </summary>
    public class Utf8JsonStreamContent : HttpContent
    {
        private readonly Action<Utf8JsonWriter> writeAction;

        public Utf8JsonStreamContent(Action<Utf8JsonWriter> writeAction)
        {
            this.writeAction = writeAction ?? throw new ArgumentNullException(nameof(writeAction));
            Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            // Пишем прямо в сетевой поток, минуя MemoryStream и промежуточные byte[]
            await using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { SkipValidation = true });

            writeAction(writer);

            await writer.FlushAsync();
        }

        protected override bool TryComputeLength(out long length)
        {
            // Длину мы не знаем заранее, HttpClient отправит запрос чанками (Chunked Transfer-Encoding)
            length = 0;
            return false;
        }
    }
}
