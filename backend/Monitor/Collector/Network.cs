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

        public SystemMetric CollectNetworkReceived()
        {
            return new SystemMetric() {
                Component = Component.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkReceivedBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        public SystemMetric CollectNetworkSent()
        {
            return new SystemMetric()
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
