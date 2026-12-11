using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Process : IMetricCollector
    {
        private readonly IReadOnlyList<IProcessCounters> _processCounters;
        private readonly int _takeAmount = 10;

        public Process(IPerformanceStatistics stats)
        {
            _processCounters = stats.GetAllProcesses();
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
                result.Add(CollectCpuUsage(process));
            }

            var topMemoryProcesses = _processCounters
                .OrderByDescending(process => process.WorkingSetMemory)
                .Take(_takeAmount)
                .ToList();

            foreach (IProcessCounters process in topMemoryProcesses)
            {
                result.Add(CollectMemoryUsage(process));
            }

            return Task.FromResult(result);
        }

        private Metric CollectCpuUsage(IProcessCounters process)
        {
            return new Metric()
            {
                Category = Category.PROCESS,
                MetricName = process.ProcessName,
                MetricType = MetricType.GAUGE,
                Value = process.CpuUtilizationPercent,
                Unit = Unit.PERCENT,
                InstanceId = $"{process.ProcessId}(parent: {process.ParentProcessId})",
            };
        }

        private Metric CollectMemoryUsage(IProcessCounters process)
        {
            return new Metric()
            {
                Category = Category.PROCESS,
                MetricName = process.ProcessName,
                MetricType = MetricType.GAUGE,
                Value = process.WorkingSetMemory / 1024 / 1024,
                Unit = Unit.MEGABYTE,
                InstanceId = $"{process.ProcessId}(parent: {process.ParentProcessId})",
            };
        }
    }
}
