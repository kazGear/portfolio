using Monitor.Domain;

namespace Monitor.Collector.Dotnet
{
    public class GarbageCollection : IMetricCollector
    {
        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                CollectTotalPauseTime(),
                CollectHeapSize(),
                CollectFragmentedSize(),
                CollectTotalCommitted(),
                CollectGeneration0CollectionCount(),
                CollectGeneration1CollectionCount(),
                CollectGeneration2CollectionCount(),
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectTotalPauseTime()
        {
            var totalPauseDuration = GC.GetTotalPauseDuration();

            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.TOTAL_PAUSE_TIME,
                MetricType = MetricType.COUNTER,
                Value = totalPauseDuration.TotalMilliseconds,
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

        private Metric CollectGeneration0CollectionCount()
        {
            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.GENERATION_0_COLLECTION_COUNT,
                MetricType = MetricType.COUNTER,
                Value = GC.CollectionCount(0),
                Unit = Unit.COUNT,
            };
        }

        private Metric CollectGeneration1CollectionCount()
        {
            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.GENERATION_1_COLLECTION_COUNT,
                MetricType = MetricType.COUNTER,
                Value = GC.CollectionCount(1),
                Unit = Unit.COUNT,
            };
        }

        private Metric CollectGeneration2CollectionCount()
        {
            return new Metric()
            {
                Category = Category.DOTNET,
                MetricName = MetricName.GENERATION_2_COLLECTION_COUNT,
                MetricType = MetricType.COUNTER,
                Value = GC.CollectionCount(2),
                Unit = Unit.COUNT,
            };
        }
    }
}