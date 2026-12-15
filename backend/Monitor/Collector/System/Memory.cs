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
                Usage(),
                TotalSize(),
            };

            return Task.FromResult(metrics);
        }

        private Metric Usage()
        {
            return new Metric() {
                Category = Category.MEMORY,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryUsedMegabytes * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric TotalSize()
        {
            return new Metric()
            {
                Category = Category.MEMORY,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryTotalMegabytes * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }
    }
}
