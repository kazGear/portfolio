using Monitor.Domain;
using PerformanceStatistics;
using System.Text.Json;

namespace Monitor.Collector.Host
{
    public class Process : IMetricCollector
    {
        private readonly IReadOnlyList<IProcessCounters> _processCounters;
        private readonly double? _totalMemoryBytes;
        private readonly int _takeAmount = 10;

        public Process(IPerformanceStatistics stats)
        {
            _processCounters = stats.GetAllProcesses();
            
            var totalMemoryMegabytes = stats.System.MemoryTotalMegabytes;
            _totalMemoryBytes = 
                totalMemoryMegabytes.HasValue
                ? totalMemoryMegabytes.Value * 1024d * 1024d
                : null;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> result = new List<Metric>();

            var topCpuProcesses = _processCounters
                .OrderByDescending(process => process.CpuUtilizationPercent)
                .Take(_takeAmount)
                .ToList();

            foreach (IProcessCounters process in topCpuProcesses)
            {
                result.Add(CpuUsageRate(process));
            }

            var topMemoryProcesses = _processCounters
                .OrderByDescending(process => process.WorkingSetMemory)
                .Take(_takeAmount)
                .ToList();

            foreach (IProcessCounters process in topMemoryProcesses)
            {
                CommonFuncs.AddMetric(result, MemoryUsageRate(process));
            }

            return Task.FromResult(result);
        }

        private Metric CpuUsageRate(IProcessCounters process)
        {
            return new Metric()
            {
                Category = Category.PROCESS,
                MetricName = process.ProcessName,
                MetricType = MetricType.GAUGE,
                Value = process.CpuUtilizationPercent,
                Unit = Unit.PERCENT,
                Others = JsonSerializer.SerializeToDocument(new { resource = "cpu" }),
                InstanceId = $"{process.ProcessId}(parent: {process.ParentProcessId})",
            };
        }

        private Metric? MemoryUsageRate(IProcessCounters process)
        {
            if (!_totalMemoryBytes.HasValue || _totalMemoryBytes.Value <= 0) return null;

            return new Metric()
            {
                Category = Category.PROCESS,
                MetricName = process.ProcessName,
                MetricType = MetricType.GAUGE,
                Value = process.WorkingSetMemory / _totalMemoryBytes.Value * 100,
                Unit = Unit.PERCENT,
                Others = JsonSerializer.SerializeToDocument(new { resource = "memory" }),
                InstanceId = $"{process.ProcessId}(parent: {process.ParentProcessId})",
            };
        }
    }
}
