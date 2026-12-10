using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    internal class Swap
    {
        private readonly IPerformanceStatistics _stats;

        public Swap(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        //public Metric CollectUsage()
        //{
        //    return new Metric() {
        //        Category = Category.SWAP,
        //        MetricName = MetricName.USAGE,
        //        MetricType = MetricType.GAUGE,
        //        Value = _stats.System.SwapUsedMegabytes, // swap の総量を取得している可能性あり
        //        Unit = Unit.MEGABYTE,
        //    };
        //}

        public Metric CollectTotal()
        {
            return new Metric()
            {
                Category = Category.SWAP,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.SwapTotalMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
