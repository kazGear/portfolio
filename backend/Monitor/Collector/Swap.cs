using Monitor.Domain;
using PerformanceStatistics; 

namespace Monitor.Collector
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
        //        Component = Component.SWAP,
        //        MetricName = MetricName.USAGE,
        //        MetricType = MetricType.GAUGE,
        //        Value = _stats.System.SwapUsedMegabytes, // swap の総量を取得している可能性あり
        //        Unit = Unit.MEGABYTE,
        //    };
        //}

        public SystemMetric CollectTotal()
        {
            return new SystemMetric()
            {
                Component = Component.SWAP,
                MetricName = MetricName.TOTAL,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.SwapTotalMegabytes,
                Unit = Unit.MEGABYTE,
            };
        }
    }
}
