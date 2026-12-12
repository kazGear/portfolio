using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Cpu : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public Cpu(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                CollectUsage()
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectUsage()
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
