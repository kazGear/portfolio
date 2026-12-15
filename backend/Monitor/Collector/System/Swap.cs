using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Swap : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public Swap(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>();

            CommonFuncs.AddMetric(metrics, TotalSize());
            CommonFuncs.AddMetric(metrics, Usage());
            CommonFuncs.AddMetric(metrics, UsageRate());

            return Task.FromResult(metrics);
        }

        private Metric? TotalSize()
        {
            var value = _stats.System.SwapTotalMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.SWAP,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? Usage()
        {
            var value = _stats.System.SwapUsedMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.SWAP,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? UsageRate()
        {
            var used = _stats.System.SwapUsedMegabytes;
            var total = _stats.System.SwapTotalMegabytes;

            if (!used.HasValue || !total.HasValue || total.Value <= 0) return null;

            return new Metric()
            {
                Category = Category.SWAP,
                MetricName = MetricName.USAGE_RATE,
                MetricType = MetricType.GAUGE,
                Value = used.Value / total.Value * 100,
                Unit = Unit.PERCENT,
            };
        }
    }
}