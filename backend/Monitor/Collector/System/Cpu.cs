using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    internal class Cpu
    {
        private readonly IPerformanceStatistics _stats;

        public Cpu(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Metric CollectUsage()
        {
            return new Metric() {
                Category = Category.CPU,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.CpuUtilizationPercent,
                Unit = Unit.PERCENT,
            };
        }
    }
}
