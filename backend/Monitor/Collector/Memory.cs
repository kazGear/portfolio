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

        public SystemMetric CollectUsage()
        {
            return new SystemMetric() {
                Component = Component.MEMORY,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.MemoryUsedMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }

        public SystemMetric CollectTotal()
        {
            return new SystemMetric()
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
