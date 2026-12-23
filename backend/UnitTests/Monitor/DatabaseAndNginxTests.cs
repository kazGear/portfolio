using CSLib.Database;
using Monitor;
using Monitor.Collector;
using Monitor.Collector.Database;
using System.Net;
using System.Text.Json;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Monitor;

public class DatabaseAndNginxTests
{
    [Theory(DisplayName = "PostgreSQLの取得失敗または結果が空の場合はメトリクスを返さないこと")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CollectAsync01(bool throws)
    {
        var collector = new Postgres(new StubDatabase(null, throws));

        Assert.Empty(await collector.CollectAsync());
    }

    [Fact(DisplayName = "PostgreSQLの統計値を値・単位・種類を持つメトリクスに変換すること")]
    public async Task CollectAsync02()
    {
        const string row = """
            {"XactCommit":11,"XactRollback":5,"CacheHitRate":92.5,"TempBytes":256,"Deadlocks":2}
            """;
        var collector = new Postgres(new StubDatabase(row));

        var metrics = await collector.CollectAsync();

        Assert.All(metrics, metric => Assert.Equal(Category.DATABASE, metric.Category));
        Assert.Equal(
            [(MetricName.TRANSACTIONS_COMMITTED, 11d, Unit.COUNT, MetricType.COUNTER),
             (MetricName.TRANSACTIONS_ROLLED_BACK, 5d, Unit.COUNT, MetricType.COUNTER),
             (MetricName.CACHE_HIT_RATE, 92.5d, Unit.PERCENT, MetricType.GAUGE),
             (MetricName.TEMPORARY_BYTES, 256d, Unit.BYTE, MetricType.COUNTER),
             (MetricName.DEADLOCKS, 2d, Unit.COUNT, MetricType.COUNTER)],
            metrics.Select(metric =>
                (metric.MetricName, metric.Value!.Value, metric.Unit, metric.MetricType)));
    }

    [Fact(DisplayName = "nginxのステータスからカウンターとゲージを読み取ること")]
    public async Task CollectAsync03()
    {
        const string status = """
            Active connections: 6
            server accepts handled requests
             20 19 40
            Reading: 1 Writing: 2 Waiting: 3
            """;
        using var client = new HttpClient(new StubHttpHandler((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/status", request.RequestUri?.AbsolutePath);
            return Task.FromResult(new HttpResponseMessage { Content = new StringContent(status) });
        }));

        var metrics = await CreateNginx(client).CollectAsync();

        Assert.All(metrics, metric =>
            Assert.Equal((Category.NGINX, Unit.COUNT), (metric.Category, metric.Unit)));
        Assert.Equal(
            [(MetricName.ACTIVE_CONNECTIONS, 6d, MetricType.GAUGE),
             (MetricName.READING_CONNECTIONS, 1d, MetricType.GAUGE),
             (MetricName.WRITING_CONNECTIONS, 2d, MetricType.GAUGE),
             (MetricName.WAITING_CONNECTIONS, 3d, MetricType.GAUGE),
             (MetricName.ACCEPTED_CONNECTIONS, 20d, MetricType.COUNTER),
             (MetricName.HANDLED_CONNECTIONS, 19d, MetricType.COUNTER),
             (MetricName.REQUESTS, 40d, MetricType.COUNTER)],
            metrics.Select(metric => (metric.MetricName, metric.Value!.Value, metric.MetricType)));
    }

    [Theory(DisplayName = "nginxのステータスが欠損または不正な場合はメトリクスを返さないこと")]
    [InlineData("Active connections: 1")]
    [InlineData("Active connections: invalid")]
    public async Task CollectAsync04(string body)
    {
        using var client = new HttpClient(new StubHttpHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage { Content = new StringContent(body) })));

        Assert.Empty(await CreateNginx(client).CollectAsync());
    }

    [Fact(DisplayName = "nginxへの通信に失敗した場合はメトリクスを返さないこと")]
    public async Task CollectAsync05()
    {
        using var client = new HttpClient(new StubHttpHandler((_, _) =>
            Task.FromException<HttpResponseMessage>(new HttpRequestException("unavailable"))));

        Assert.Empty(await CreateNginx(client).CollectAsync());
    }

    private static IMetricCollector CreateNginx(HttpClient client)
    {
        var configuration = TestConfiguration.Create(
            ("Monitor:Nginx:StatusUrl", "http://example.test/status"));
        var type = typeof(IMetricCollector).Assembly.GetType(
            "Monitor.Collector.WebServer.Nginx", throwOnError: true)!;

        return Assert.IsAssignableFrom<IMetricCollector>(
            Activator.CreateInstance(type, configuration, client));
    }

    private sealed class StubDatabase(string? row, bool throws = false) : IDatabase
    {
        public Task<IEnumerable<T>> Select<T>(string query)
        {
            if (throws) return Task.FromException<IEnumerable<T>>(new InvalidOperationException());
            IEnumerable<T> rows = row is null ? [] : [JsonSerializer.Deserialize<T>(row)!];
            return Task.FromResult(rows);
        }

        public Task<IEnumerable<T>> Select<T>(string query, object parameters) =>
            throw new NotSupportedException();

        public Task<int> Execute(string query) => throw new NotSupportedException();

        public Task<int> Execute(string query, object parameters) => throw new NotSupportedException();
    }
}
