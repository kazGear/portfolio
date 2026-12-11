using Monitor.Domain;

namespace Monitor.Collector
{
    public interface IMetricCollector
    {
        public IList<Metric> Collect();
    }
}
