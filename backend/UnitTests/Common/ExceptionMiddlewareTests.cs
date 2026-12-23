using CSLib.Middleware;
using CSLib.Notify;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using Xunit;

namespace UnitTests.Common;

public class ExceptionMiddlewareTests
{
    [Fact(DisplayName = "正常なレスポンスをそのまま返すこと")]
    public async Task Invoke01()
    {
        var context = new DefaultHttpContext();
        var notifier = new RecordingNotifier();
        var middleware = Create(request =>
        {
            request.Response.StatusCode = StatusCodes.Status204NoContent;
            return Task.CompletedTask;
        }, notifier);

        await middleware.Invoke(context);

        Assert.Equal(StatusCodes.Status204NoContent, context.Response.StatusCode);
        Assert.Empty(notifier.Messages);
    }

    [Theory(DisplayName = "例外通知に失敗しても固定のJSONを500で返すこと")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Invoke02(bool notificationFails)
    {
        var notifier = new RecordingNotifier(notificationFails);
        var middleware = Create(
            _ => throw new InvalidOperationException("internal detail"), notifier);

        await AssertInternalError(middleware, $"/test/{Guid.NewGuid():N}");

        Assert.Contains("internal detail", Assert.Single(notifier.Messages));
    }

    [Fact(DisplayName = "同じ例外を同じ時間帯に重複通知しないこと")]
    public async Task Invoke03()
    {
        var path = $"/test/{Guid.NewGuid():N}";
        var notifier = new RecordingNotifier();
        var middleware = Create(_ => throw new InvalidOperationException("same error"), notifier);
        var before = DateTime.Now;

        await AssertInternalError(middleware, path);
        await AssertInternalError(middleware, path);
        await AssertInternalError(middleware, path);

        var after = DateTime.Now;
        if (before.Hour == after.Hour) Assert.Single(notifier.Messages);
        else Assert.InRange(notifier.Messages.Count, 1, 2);
    }

    private static ExceptionMiddleware Create(RequestDelegate next, INotify notifier) =>
        new(next, NullLogger<ExceptionMiddleware>.Instance, notifier);

    private static async Task AssertInternalError(ExceptionMiddleware middleware, string path)
    {
        using var services = new ServiceCollection().AddOptions().BuildServiceProvider();
        using var body = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Request.Path = path;
        context.Response.Body = body;

        await middleware.Invoke(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.StartsWith("application/json", context.Response.ContentType);
        body.Position = 0;
        using var json = await JsonDocument.ParseAsync(body);
        var message = json.RootElement.GetProperty("message").GetString();
        Assert.Equal("Internal Server Error.\n", message);
        Assert.Single(json.RootElement.EnumerateObject());
    }

    private sealed class RecordingNotifier(bool fail = false) : INotify
    {
        public List<string> Messages { get; } = [];

        public Task NotifyAsync(string message)
        {
            Messages.Add(message);
            return fail ? Task.FromException(new HttpRequestException("unavailable"))
                : Task.CompletedTask;
        }
    }
}
