using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Swap : IMetricCollector
    {
        private readonly IPerformanceStatistics _status;

        public Swap(IPerformanceStatistics stats)
        {
            _status = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                CollectTotalSize(),
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectTotalSize()
        {
            return new Metric()
            {
                Category = Category.SWAP,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = _status.System.SwapTotalMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
