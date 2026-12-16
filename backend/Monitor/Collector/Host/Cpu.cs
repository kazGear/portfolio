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

            if (overallUsageRate != null) metrics.Add(overallUsageRate);

            var coreUsages = _stats.System.PerCoreCpuUtilizationPercent;
            for (var coreIndex = 0; coreIndex < coreUsages.Count; coreIndex++)
            {
                metrics.Add(CoreUsageRate(coreIndex, coreUsages[coreIndex]));
            }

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

        private Metric CoreUsageRate(int coreIndex, double usageRate)
        {
            return new Metric()
            {
                Category = Category.CPU,
                MetricName = MetricName.CPU_CORE_USAGE,
                MetricType = MetricType.GAUGE,
                Value = usageRate,
                Unit = Unit.PERCENT,
                InstanceId = $"cpu-{coreIndex}",
            };
        }
    }
}
