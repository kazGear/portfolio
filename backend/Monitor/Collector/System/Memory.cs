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
            IList<Metric> metrics = new List<Metric>();

            CommonFuncs.AddMetric(metrics, Usage());
            CommonFuncs.AddMetric(metrics, TotalSize());
            CommonFuncs.AddMetric(metrics, FreeSize());
            CommonFuncs.AddMetric(metrics, UsageRate());

            return Task.FromResult(metrics);
        }

        private Metric? Usage()
        {
            var value = _stats.System.MemoryUsedMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.MEMORY,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? TotalSize()
        {
            var value = _stats.System.MemoryTotalMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.MEMORY,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? FreeSize()
        {
            var value = _stats.System.MemoryFreeMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.MEMORY,
                MetricName = MetricName.FREE_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? UsageRate()
        {
            var used = _stats.System.MemoryUsedMegabytes;
            var total = _stats.System.MemoryTotalMegabytes;

            if (!used.HasValue || !total.HasValue || total.Value <= 0) return null;

            return new Metric()
            {
                Category = Category.MEMORY,
                MetricName = MetricName.USAGE_RATE,
                MetricType = MetricType.GAUGE,
                Value = used.Value / total.Value * 100,
                Unit = Unit.PERCENT,
            };
        }
    }
}