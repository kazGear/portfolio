using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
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
            
            var overallUsage = OverallUsage();

            if (overallUsage != null) metrics.Add(overallUsage);

            var coreUsages = _stats.System.PerCoreCpuUtilizationPercent;
            for (var coreIndex = 0; coreIndex < coreUsages.Count; coreIndex++)
            {
                metrics.Add(CoreUsage(coreIndex, coreUsages[coreIndex]));
            }

            return Task.FromResult(metrics);
        }

        private Metric? OverallUsage()
        {
            var value = _stats.System.CpuUtilizationPercent;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.CPU,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.PERCENT,
                InstanceId = "overall",
            };
        }

        private Metric CoreUsage(int coreIndex, double usage)
        {
            return new Metric()
            {
                Category = Category.CPU,
                MetricName = MetricName.CPU_CORE_USAGE,
                MetricType = MetricType.GAUGE,
                Value = usage,
                Unit = Unit.PERCENT,
                InstanceId = $"cpu-{coreIndex}",
            };
        }
    }
}