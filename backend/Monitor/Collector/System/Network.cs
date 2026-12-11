using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Network : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public Network(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public IList<Metric> Collect()
        {
            return new List<Metric>()
            {
                CollectNetworkReceived(),
                CollectNetworkSent(),
            };
        }

        private Metric CollectNetworkReceived()
        {
            return new Metric() {
                Category = Category.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkReceivedBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        private Metric CollectNetworkSent()
        {
            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.SENT,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkSentBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }
    }
}
