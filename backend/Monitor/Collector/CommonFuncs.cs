using Monitor.Domain;

namespace Monitor.Collector
{
    internal static class CommonFuncs
    {
        internal static void AddMetric<T>(IList<T> metrics, T? metric)
        {
            if (metric != null) metrics.Add(metric);
        }

    }
}
