using Monitor.Domain;
using PerformanceStatistics; 

namespace Monitor.Collector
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
                Component = Component.MEMORY,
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
                Component = Component.MEMORY,
                MetricName = MetricName.TOTAL,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryTotalMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
