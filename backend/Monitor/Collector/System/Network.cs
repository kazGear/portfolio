using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    internal class Network
    {
        private readonly IPerformanceStatistics _stats;

        public Network(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Metric CollectNetworkReceived()
        {
            return new Metric() {
                Category = Category.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkReceivedBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        public Metric CollectNetworkSent()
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
