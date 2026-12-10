using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    internal class Memory
    {
        private readonly IPerformanceStatistics _stats;

        public Memory(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Metric CollectUsage()
        {
            return new Metric() {
                Category = Category.MEMORY,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryUsedMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }

        public Metric CollectTotal()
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
