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

        public OsMetric CollectUsage()
        {
            return new OsMetric() {
                Component = Component.DISK,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.TotalDiskUsedMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }

        public OsMetric CollectTotal()
        {
            return new OsMetric()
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
