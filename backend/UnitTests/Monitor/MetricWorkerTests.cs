using Microsoft.Extensions.Logging.Abstractions;
using Monitor.Collector;
using Monitor.Domain;
using Monitor.Worker;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Monitor;

public class MetricWorkerTests
{
    [Fact(DisplayName = "コレクターが例外を投げた場合はワーカーが終了すること")]
    public async Task ExecuteAsync01()
    {
        var configuration = TestConfiguration.Create(("ApiSettings:BaseUrl", "http://example.test"));
        var failure = new InvalidOperationException("Collection failed.");
        using var worker = new MetricWorker(NullLogger<MetricWorker>.Instance,
            configuration, [new FailingCollector(failure)]);

        await worker.StartAsync(CancellationToken.None);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => worker.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5)));

        Assert.Same(failure, error);
    }

    private sealed class FailingCollector(Exception failure) : IMetricCollector
    {
        public Task<IList<Metric>> CollectAsync() => Task.FromException<IList<Metric>>(failure);
    }
}
