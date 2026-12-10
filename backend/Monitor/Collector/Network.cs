using Monitor.Domain;
using PerformanceStatistics; 

namespace Monitor.Collector
{
    internal class Network
    {
        private readonly IPerformanceStatistics _stats;

        public Network(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public OsMetric CollectNetworkReceived()
        {
            return new OsMetric() {
                Component = Component.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkReceivedBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        public OsMetric CollectNetworkSent()
        {
            return new OsMetric()
            {
                Component = Component.NETWORK,
                MetricName = MetricName.SENT,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkSentBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }
    }
}
