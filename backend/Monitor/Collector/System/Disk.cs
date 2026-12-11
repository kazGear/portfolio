using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Disk : IMetricCollector
    {
        private readonly IPerformanceStatistics _status;

        public Disk(IPerformanceStatistics stats)
        {
            _status = stats;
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
                Category = Category.DISK,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _status.System.TotalDiskUsedMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }

        private Metric CollectTotalSize()
        {
            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = _status.System.TotalDiskSizeMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
