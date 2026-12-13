using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class GarbageCollection : IMetricCollector
    {
        public GarbageCollection(IPerformanceStatistics stats)
        {

        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                CollectTotalPauseTime(),
                CollectHeapSize(),
                CollectFragmentedSize(),
                CollectTotalCommitted(),
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectTotalPauseTime()
        {
            var totalPauseDuration = GC.GetTotalPauseDuration();
            var milliseconds = totalPauseDuration.Milliseconds;

            return new Metric() {
                Category = Category.DOTNET,
                MetricName = MetricName.TOTAL_PAUSE_TIME,
                MetricType = MetricType.COUNTER,
                Value = milliseconds,
                Unit = Unit.MILLISECOND,
            };
        }

        private Metric CollectHeapSize()
        {
            var value = GC.GetGCMemoryInfo().HeapSizeBytes;

            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.HEAP_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.BYTE,
            };
        }

        private Metric CollectFragmentedSize()
        {
            var value = GC.GetGCMemoryInfo().FragmentedBytes;

            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.FRAGMENTED_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.BYTE,
            };
        }

        private Metric CollectTotalCommitted()
        {
            var value = GC.GetGCMemoryInfo().TotalCommittedBytes;

            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.TOTAL_COMMITED_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.BYTE,
            };
        }
    }
}
