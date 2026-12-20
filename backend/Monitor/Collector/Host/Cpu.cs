using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.Host
{
    public class Cpu : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public Cpu(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>();

            var overallUsageRate = OverallUsageRate();

            CommonFuncs.AddMetric(metrics, overallUsageRate);

            return Task.FromResult(metrics);
        }

        private Metric? OverallUsageRate()
        {
            var value = _stats.System.CpuUtilizationPercent;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.CPU,
                MetricName = MetricName.USAGE_RATE,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.PERCENT,
                InstanceId = "overall",
            };
        }
    }
}
