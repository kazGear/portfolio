using CSLib.Notify;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Common;

public class NotifyTests
{
    [Fact(DisplayName = "設定されたWebhookに通知メッセージをJSONで送信すること")]
    public async Task NotifyAsync01()
    {
        const string url = "https://example.test/webhook";
        using var client = new HttpClient(new StubHttpHandler(async (request, token) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal(url, request.RequestUri?.AbsoluteUri);
            using var body = await JsonDocument.ParseAsync(
                await request.Content!.ReadAsStreamAsync(token), cancellationToken: token);
            Assert.Equal("監視メッセージ", body.RootElement.GetProperty("content").GetString());
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }));
        var configuration = TestConfiguration.Create(("Discord:WebhookUrl", url));
        var notifier = new NotifyDiscord(client, configuration);

        await notifier.NotifyAsync("監視メッセージ");
    }

    [Theory(DisplayName = "Webhookが未設定の場合は例外になること")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void NotifyDiscord01(string? url)
    {
        using var client = new HttpClient(new StubHttpHandler(
            (_, _) => throw new InvalidOperationException()));
        var configuration = TestConfiguration.Create(("Discord:WebhookUrl", url));

        Assert.Throws<InvalidOperationException>(() => new NotifyDiscord(client, configuration));
    }

    [Fact(DisplayName = "通知先がエラーを返した場合は例外になること")]
    public async Task NotifyAsync02()
    {
        using var client = new HttpClient(new StubHttpHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))));
        var configuration = TestConfiguration.Create(
            ("Discord:WebhookUrl", "https://example.test/hook"));
        var notifier = new NotifyDiscord(client, configuration);

        var error = await Assert.ThrowsAsync<HttpRequestException>(
            () => notifier.NotifyAsync("test"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, error.StatusCode);
    }

    [Fact(DisplayName = "通知文にHTTPメソッド・パス・例外情報を含めること")]
    public void CreateMessage01()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/unit-test";
        context.Request.QueryString = new QueryString("?value=query-only-marker");
        var exception = new InvalidOperationException("test failure");

        var message = new MessageApiError().CreateMessage(context, exception);

        Assert.Contains("POST /unit-test", message);
        Assert.Contains(nameof(InvalidOperationException), message);
        Assert.Contains("test failure", message);
        Assert.Contains("Time:", message);
        Assert.DoesNotContain("query-only-marker", message);
    }
}
