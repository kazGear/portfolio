using Monitor.Domain;

namespace Monitor.Collector.Dotnet
{
    public class Runtime : IMetricCollector
    {
        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>()
            {
                ThreadPoolThreadCount(),
                ThreadPoolPendingWorkItemCount(),
                ThreadPoolCompletedWorkItemCount(),
                LockContentionCount(),
            };

            return Task.FromResult(metrics);
        }

        private Metric ThreadPoolThreadCount()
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

        private Metric ThreadPoolPendingWorkItemCount()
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

        private Metric ThreadPoolCompletedWorkItemCount()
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

        private Metric LockContentionCount()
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
