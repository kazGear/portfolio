using Monitor.Domain;
using PerformanceStatistics;
using System.Text.Json;

namespace Monitor.Collector.Host
{
    internal sealed record ProcessUsage(
        int? Id, int? ParentId, string Name, double? CpuPercent, double? MemoryPercent
        );

    public class Process : IMetricCollector
    {
        private const int TakeAmount = 10;
        private readonly Func<IReadOnlyList<ProcessUsage>> _readProcesses;

        public Process(IPerformanceStatistics stats)
        {
            if (OperatingSystem.IsLinux())
            {
                var inContainer = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER");
                var procPath = inContainer == "true" ? "/host/proc" : "/proc";
                _readProcesses = new LinuxProcessSampler(procPath).Read;
                return;
            }

            _readProcesses = new WindowsProcessSampler(stats).Read;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            var processes = _readProcesses(); // OSに応じたプロセス収集
            IList<Metric> metrics = new List<Metric>();

            var topCpu = processes
                .Where(process => process.CpuPercent.HasValue)
                .OrderByDescending(process => process.CpuPercent)
                .Take(TakeAmount);
            foreach (var process in topCpu)
            {
                metrics.Add(CreateMetric(process, "cpu", process.CpuPercent));
            }

            var topMemory = processes
                .Where(process => process.MemoryPercent.HasValue)
                .OrderByDescending(process => process.MemoryPercent)
                .Take(TakeAmount);
            foreach (var process in topMemory)
            {
                metrics.Add(CreateMetric(process, "memory", process.MemoryPercent));
            }

            return Task.FromResult(metrics);
        }

        private static Metric CreateMetric(ProcessUsage process, string resource, double? value)
        {
            return new Metric()
            {
                Category = Category.PROCESS,
                MetricName = process.Name,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.PERCENT,
                Others = JsonSerializer.SerializeToDocument(new { resource }),
                InstanceId = $"{process.Id}(parent: {process.ParentId})",
            };
        }
    }
}
