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
            IList<Metric> metrics = new List<Metric>()
            {
                NetworkReceived(),
                NetworkSent(),
            };

            return Task.FromResult(metrics);
        }

        private Metric NetworkReceived()
        {
            return new Metric() {
                Category = Category.NETWORK,
                MetricName = MetricName.RECEIVE,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkReceivedBytesPerSecond / 1000d,
                Unit = Unit.BYTE + "/" + Unit.MILLISECOND,
            };
        }

        private Metric NetworkSent()
        {
            return new Metric()
            {
                Category = Category.NETWORK,
                MetricName = MetricName.SENT,
                MetricType = MetricType.GAUGE,
                Value = _stats.System.NetworkSentBytesPerSecond / 1000d,
                Unit = Unit.BYTE + "/" + Unit.MILLISECOND,
            };
        }
    }
}
