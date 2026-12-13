using Monitor.Domain;
using PerformanceStatistics;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Diagnostics.Tracing;

namespace Monitor.Collector.System
{
    public class GarbageCollection : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public GarbageCollection(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            Console.WriteLine("not implement: metric garbage collection.");

            IList<Metric> metrics = new List<Metric>()
            {
                CollectUsage()
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectUsage()
        {
            var totalPauseDuration = GC.GetTotalPauseDuration();
            var totalMomeryFalse = GC.GetTotalMemory(false);
            var totalMomeryTrue = GC.GetTotalMemory(true);

            return new Metric() {
                //Category = Category.CPU,
                //MetricName = MetricName.USAGE,
                //MetricType = MetricType.GAUGE,
                //Value = _stats.System.CpuUtilizationPercent,
                //Unit = Unit.PERCENT,
            };
        }
    }
}
