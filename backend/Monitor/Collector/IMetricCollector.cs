using Monitor.Domain;

namespace Monitor.Collector
{
    public interface IMetricCollector
    {
        public Task<IList<Metric>> CollectAsync();
    }
}
