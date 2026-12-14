using Monitor.Domain;

namespace Monitor.Collector.Dotnet
{
    public class Runtime : IMetricCollector
    {
        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                CollectThreadPoolThreadCount(),
                CollectThreadPoolPendingWorkItemCount(),
                CollectThreadPoolCompletedWorkItemCount(),
                CollectLockContentionCount(),
            };

            return Task.FromResult(metrics);
        }

        private Metric CollectThreadPoolThreadCount()
        {
            return new Metric()
            {
                Category = Category.RUNTIME,
                MetricName = MetricName.THREAD_POOL_THREAD_COUNT,
                MetricType = MetricType.GAUGE,
                Value = ThreadPool.ThreadCount,
                Unit = Unit.COUNT,
            };
        }

        private Metric CollectThreadPoolPendingWorkItemCount()
        {
            return new Metric()
            {
                Category = Category.RUNTIME,
                MetricName = MetricName.THREAD_POOL_PENDING_WORK_ITEM_COUNT,
                MetricType = MetricType.GAUGE,
                Value = ThreadPool.PendingWorkItemCount,
                Unit = Unit.COUNT,
            };
        }

        private Metric CollectThreadPoolCompletedWorkItemCount()
        {
            return new Metric()
            {
                Category = Category.RUNTIME,
                MetricName = MetricName.THREAD_POOL_COMPLETED_WORK_ITEM_COUNT,
                MetricType = MetricType.COUNTER,
                Value = ThreadPool.CompletedWorkItemCount,
                Unit = Unit.COUNT,
            };
        }

        private Metric CollectLockContentionCount()
        {
            return new Metric()
            {
                Category = Category.RUNTIME,
                MetricName = MetricName.LOCK_CONTENTION_COUNT,
                MetricType = MetricType.COUNTER,
                Value = global::System.Threading.Monitor.LockContentionCount,
                Unit = Unit.COUNT,
            };
        }
    }
}
