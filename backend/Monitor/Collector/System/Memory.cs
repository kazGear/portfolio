using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Memory : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public Memory(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                CollectUsage(),
                CollectTotalSize(),
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectUsage()
        {
            return new Metric() {
                Category = Category.MEMORY,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryUsedMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }

        private Metric CollectTotalSize()
        {
            return new Metric()
            {
                Category = Category.MEMORY,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryTotalMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
