using Monitor;
using Monitor.Collector.Dotnet;
using Xunit;

namespace UnitTests.Monitor;

public class RuntimeCollectorTests
{
    [Fact(DisplayName = "スレッド数と完了した作業数をそれぞれのメトリクス種別で返すこと")]
    public async Task CollectAsync01()
    {
        var metrics = await new Runtime().CollectAsync();

        Assert.All(metrics, metric => Assert.Equal(Category.DOTNET, metric.Category));
        var threads = Assert.Single(metrics,
            metric => metric.MetricName == MetricName.THREAD_POOL_THREAD_COUNT);
        var completed = Assert.Single(metrics,
            metric => metric.MetricName == MetricName.THREAD_POOL_COMPLETED_WORK_ITEM_COUNT);
        Assert.Equal((MetricType.GAUGE, Unit.COUNT), (threads.MetricType, threads.Unit));
        Assert.Equal((MetricType.COUNTER, Unit.COUNT), (completed.MetricType, completed.Unit));
    }

    [Fact(DisplayName = "GCの停止時間を秒、ヒープ容量をバイトで返すこと")]
    public async Task CollectAsync02()
    {
        var metrics = await new GarbageCollection().CollectAsync();

        Assert.All(metrics, metric => Assert.Equal(Category.DOTNET, metric.Category));
        var pause = Assert.Single(metrics,
            metric => metric.MetricName == MetricName.TOTAL_PAUSE_TIME);
        var heap = Assert.Single(metrics, metric => metric.MetricName == MetricName.HEAP_SIZE);
        Assert.Equal((MetricType.COUNTER, Unit.SECOND), (pause.MetricType, pause.Unit));
        Assert.Equal((MetricType.GAUGE, Unit.BYTE), (heap.MetricType, heap.Unit));
    }
}
