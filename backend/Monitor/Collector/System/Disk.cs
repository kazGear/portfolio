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
                Usage(),
                TotalSize(),
            };

            return Task.FromResult(metrics);
        }

        private Metric Usage()
        {
            return new Metric() {
                Category = Category.DISK,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = _status.System.TotalDiskUsedMegabytes * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric TotalSize()
        {
            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = _status.System.TotalDiskSizeMegabytes * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }
    }
}
