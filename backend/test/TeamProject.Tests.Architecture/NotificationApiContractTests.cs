using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.Notifications;
using TeamProject.Integrations.Notifications.Contract;

public class NotificationApiContractTests
{
    [Theory]
    [InlineData(HttpStatusCode.Accepted, NotificationChannel.Email, "email")]
    [InlineData(HttpStatusCode.Accepted, NotificationChannel.MobileApp, "mapp")]
    [InlineData(HttpStatusCode.TooManyRequests, NotificationChannel.Email, "email")]
    [InlineData(HttpStatusCode.ServiceUnavailable, NotificationChannel.Email, "email")]
    public async Task SendsRequestedChannelAndPreservesResponseStatus(
        HttpStatusCode responseStatus, NotificationChannel channel, string expectedChannel)
    {
        var handler = new RecordingHandler(responseStatus);
        var services = new ServiceCollection()
            .UseNotificationService(options =>
            {
                options.SetBaseUrl("https://notification.test/");
                options.UseBasicAuth("test-user", "test-password");
                options.SetSenderId(42);
            })
            .AddSingleton<IHttpClientFactory>(handler);
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<INotificationService>();

        Task SendAsync() => client.NotifyAsync("test-student", new NotificationMessage("Задача", "Описание"),
            channel, TestContext.Current.CancellationToken);

        if (responseStatus == HttpStatusCode.Accepted)
        {
            await SendAsync();
        }
        else
        {
            var error = await Assert.ThrowsAsync<HttpRequestException>(SendAsync);
            Assert.Equal(responseStatus, error.StatusCode);
            Assert.DoesNotContain("private response", error.Message);
        }

        Assert.Equal(1, handler.RequestCount);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal(new Uri("https://notification.test/external/message/"), handler.Url);
        Assert.Equal($"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes("test-user:test-password"))}", handler.Authorization);
        using var body = JsonDocument.Parse(handler.Body!);
        Assert.Equal(42, body.RootElement.GetProperty("sender_id").GetInt32());
        Assert.Equal(expectedChannel, Assert.Single(body.RootElement.GetProperty("channel").EnumerateArray()).GetString());
        Assert.Equal("test-student", Assert.Single(body.RootElement.GetProperty("recipient").EnumerateArray()).GetString());
        Assert.Equal("Задача", body.RootElement.GetProperty("subject").GetString());
        Assert.Equal("Описание", body.RootElement.GetProperty("content").GetString());
    }

    private sealed class RecordingHandler(HttpStatusCode responseStatus) : HttpMessageHandler, IHttpClientFactory
    {
        public int RequestCount { get; private set; }
        public HttpMethod? Method { get; private set; }
        public Uri? Url { get; private set; }
        public string? Authorization { get; private set; }
        public string? Body { get; private set; }

        public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            Method = request.Method;
            Url = request.RequestUri;
            Authorization = request.Headers.Authorization?.ToString();
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(responseStatus) { Content = new StringContent("private response") };
        }
    }
}
