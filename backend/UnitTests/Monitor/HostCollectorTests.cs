using Monitor;
using Monitor.Collector.Host;
using Monitor.Domain;
using PerformanceStatistics;
using System.Net.NetworkInformation;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Monitor;

public class HostCollectorTests
{
    private const double BytesPerMegabyte = 1024 * 1024;

    [Theory(DisplayName = "CPU使用率をパーセントで返し、値が欠けている場合は省略すること")]
    [InlineData(null)]
    [InlineData(12.5)]
    public async Task CollectAsync01(double? usage)
    {
        var collector = new Cpu(new Stats(new Counters { CpuUtilizationPercent = usage }));
        var metrics = await collector.CollectAsync();

        if (usage is null)
        {
            Assert.Empty(metrics);
            return;
        }

        var metric = Assert.Single(metrics);
        Assert.Equal((Category.CPU, "overall"), (metric.Category, metric.InstanceId));
        AssertMetric(metric, MetricName.USAGE_RATE, usage.Value, Unit.PERCENT);
    }

    [Fact(DisplayName = "メモリとスワップの容量をバイトに変換し、使用率を計算すること")]
    public async Task CollectAsync02()
    {
        var stats = new Stats(new Counters
        {
            MemoryFreeMegabytes = 3, MemoryUsedMegabytes = 1, MemoryTotalMegabytes = 4,
            SwapTotalMegabytes = 8, SwapUsedMegabytes = 2
        });

        var memory = await new Memory(stats).CollectAsync();
        var swap = await new Swap(stats).CollectAsync();

        Assert.Collection(memory,
            metric => AssertMetric(metric, MetricName.FREE_SIZE, 3 * BytesPerMegabyte, Unit.BYTE),
            metric => AssertMetric(metric, MetricName.USAGE_RATE, 25, Unit.PERCENT));
        Assert.Collection(swap,
            metric => AssertMetric(metric, MetricName.TOTAL_SIZE, 8 * BytesPerMegabyte, Unit.BYTE),
            metric => AssertMetric(metric, MetricName.USAGE_RATE, 25, Unit.PERCENT));
    }

    [Theory(DisplayName = "必要な値がない場合はメモリとスワップの使用率を返さないこと")]
    [InlineData(null, null)]
    [InlineData(0d, 0d)]
    [InlineData(4d, null)]
    public async Task CollectAsync03(
        double? total, double? used)
    {
        var stats = new Stats(new Counters
        {
            MemoryUsedMegabytes = used, MemoryTotalMegabytes = total,
            SwapUsedMegabytes = used, SwapTotalMegabytes = total
        });

        Assert.Empty(await new Memory(stats).CollectAsync());
        Assert.DoesNotContain(await new Swap(stats).CollectAsync(),
            metric => metric.MetricName == MetricName.USAGE_RATE);
    }

    [Theory(DisplayName = "ディスク容量が有効な場合だけ容量メトリクスを返すこと")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CollectAsync04(bool capacityEnabled)
    {
        var stats = new Stats(new Counters
        {
            TotalDiskSizeMegabytes = 8, TotalDiskFreeMegabytes = 6, TotalDiskUsedMegabytes = 2,
            TotalDiskReadBytesPerSecond = 123
        });
        var configuration = TestConfiguration.Create(
            ("Monitor:Host:DiskSpaceEnabled", capacityEnabled.ToString()));

        var metrics = await new Disk(stats, configuration).CollectAsync();

        Assert.Equal(capacityEnabled ? 4 : 1, metrics.Count);
        AssertMetric(metrics.Last(), MetricName.DISK_READ_BYTES_PER_SECOND, 123, "B/s");
        if (!capacityEnabled) return;

        AssertMetric(metrics[0], MetricName.USAGE_RATE, 25, Unit.PERCENT);
        AssertMetric(metrics[1], MetricName.TOTAL_SIZE, 8 * BytesPerMegabyte, Unit.BYTE);
        AssertMetric(metrics[2], MetricName.FREE_SIZE, 6 * BytesPerMegabyte, Unit.BYTE);
    }

    [Fact(DisplayName = "ホスト全体とインターフェイス別のネットワーク指標を区別すること")]
    public async Task CollectAsync05()
    {
        var stats = new Stats(new Counters
        {
            NetworkReceivedBytesPerSecond = 150,
            NetworkInterfaces =
            [
                new()
                {
                    Name = "eth0", ReceivedBytesPerSecond = 100,
                    SentBytesPerSecond = 60, ReceivedPacketsPerSecond = 5
                }
            ]
        });

        var metrics = await new Network(stats).CollectAsync();

        Assert.Collection(metrics,
            metric => AssertNetwork(metric, MetricName.RECEIVE, 150, "B/s", null),
            metric => AssertNetwork(metric, MetricName.RECEIVE, 100, "B/s", "eth0"),
            metric => AssertNetwork(metric, MetricName.SENT, 60, "B/s", "eth0"),
            metric => AssertNetwork(metric, MetricName.RECEIVED_PACKETS_PER_SECOND,
                5, "count/s", "eth0"));
    }

    private static void AssertNetwork(
        Metric metric, string name, double value, string unit, string? instanceId)
    {
        AssertMetric(metric, name, value, unit);
        Assert.Equal(instanceId, metric.InstanceId);
    }

    private static void AssertMetric(Metric metric, string name, double value, string unit) =>
        Assert.Equal((name, value, unit, MetricType.GAUGE),
            (metric.MetricName, metric.Value, metric.Unit, metric.MetricType));

    private sealed class Stats(ISystemCounters counters) : IPerformanceStatistics
    {
        public ISystemCounters System => counters;
        public List<string> MonitoredProcessNames { get; set; } = [];
        public Dictionary<string, List<IProcessCounters>> MonitoredProcesses =>
            throw new NotSupportedException();
        public TcpConnectionInformation[] ActiveTcpConnections => throw new NotSupportedException();
        public SystemInfo SystemInfo => throw new NotSupportedException();
        public IReadOnlyList<IProcessCounters> GetAllProcesses() =>
            throw new NotSupportedException();

        public TcpConnectionInformation[] GetActiveTcpConnections(
            int? localPort, int? remotePort) =>
            throw new NotSupportedException();

        public void Dispose() { }
    }

    private sealed class Counters : ISystemCounters
    {
        public double? CpuUtilizationPercent { get; init; }
        public double? MemoryFreeMegabytes { get; init; }
        public double? MemoryTotalMegabytes { get; init; }
        public double? MemoryUsedMegabytes { get; init; }
        public double? SwapTotalMegabytes { get; init; }
        public double? SwapUsedMegabytes { get; init; }
        public double? TotalDiskFreeMegabytes { get; init; }
        public double? TotalDiskSizeMegabytes { get; init; }
        public double? TotalDiskUsedMegabytes { get; init; }
        public double? TotalDiskReadBytesPerSecond { get; init; }
        public double? TotalDiskWriteBytesPerSecond { get; init; }
        public double? NetworkReceivedBytesPerSecond { get; init; }
        public double? NetworkSentBytesPerSecond { get; init; }
        public IReadOnlyList<NetworkInterfaceCounters> NetworkInterfaces { get; init; } = [];
        public int? TotalDiskReadOperations => throw new NotSupportedException();
        public int? TotalDiskWriteOperations => throw new NotSupportedException();
        public int? TotalDiskReadQueue => throw new NotSupportedException();
        public int? TotalDiskWriteQueue => throw new NotSupportedException();
        public double? TotalDiskFreePercent => throw new NotSupportedException();
        public IReadOnlyList<double> PerCoreCpuUtilizationPercent =>
            throw new NotSupportedException();
        public IReadOnlyList<VolumeInfo> Volumes => throw new NotSupportedException();
        public double? LoadAverage1 => throw new NotSupportedException();
        public double? LoadAverage5 => throw new NotSupportedException();
        public double? LoadAverage15 => throw new NotSupportedException();
    }
}
