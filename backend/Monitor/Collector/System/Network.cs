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

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>();

            CommonFuncs.AddMetric(metrics, NetworkReceived());
            CommonFuncs.AddMetric(metrics, NetworkSent());

            foreach (var networkInterface in _stats.System.NetworkInterfaces)
            {
                metrics.Add(InterfaceReceived(networkInterface));
                metrics.Add(InterfaceSent(networkInterface));

                CommonFuncs.AddMetric(metrics, InterfaceReceivedPackets(networkInterface));
                CommonFuncs.AddMetric(metrics, InterfaceSentPackets(networkInterface));
            }

            return Task.FromResult(metrics);
        }

        private Metric? NetworkReceived()
        {
            var value = _stats.System.NetworkReceivedBytesPerSecond;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        private Metric? NetworkSent()
        {
            var value = _stats.System.NetworkSentBytesPerSecond;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.SENT,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        private Metric InterfaceReceived(NetworkInterfaceCounters networkInterface)
        {
            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = networkInterface.ReceivedBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
                InstanceId = networkInterface.Name,
            };
        }

        private Metric InterfaceSent(NetworkInterfaceCounters networkInterface)
        {
            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.SENT,
                MetricType = MetricType.GAUGE,
                Value = networkInterface.SentBytesPerSecond,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
                InstanceId = networkInterface.Name,
            };
        }

        private Metric? InterfaceReceivedPackets(NetworkInterfaceCounters networkInterface)
        {
            var value = networkInterface.ReceivedPacketsPerSecond;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.RECEIVED_PACKETS_PER_SECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.COUNT + "/" + Unit.SECOND,
                InstanceId = networkInterface.Name,
            };
        }

        private Metric? InterfaceSentPackets(NetworkInterfaceCounters networkInterface)
        {
            var value = networkInterface.SentPacketsPerSecond;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.SENT_PACKETS_PER_SECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.COUNT + "/" + Unit.SECOND,
                InstanceId = networkInterface.Name,
            };
        }
    }
}