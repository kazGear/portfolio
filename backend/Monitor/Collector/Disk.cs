using Monitor.Domain;
using PerformanceStatistics; 

namespace Monitor.Collector
{
    internal class Disk
    {
        private readonly IPerformanceStatistics _stats;

        public Disk(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Metric CollectUsage()
        {
            return new Metric() {
                Component = Component.DISK,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.TotalDiskUsedMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }

        public Metric CollectTotal()
        {
            return new Metric()
            {
                Component = Component.DISK,
                MetricName = MetricName.TOTAL,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.TotalDiskSizeMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
