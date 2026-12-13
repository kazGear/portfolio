using Monitor.Domain;
using PerformanceStatistics;
using Repository.Repository;

namespace Monitor.Collector.System
{
    public class Posgre : IMetricCollector
    {
        private readonly IDatabase _db;
        private readonly IPerformanceStatistics _stats;

        public Posgre(IPerformanceStatistics stats, IDatabase db)
        {
            _db = db;
            _stats = stats;
        }

        public async Task<IList<Metric>> CollectAsync()
        {
            try
            {
                Console.WriteLine($"not implement: metric posgre.");
                var data = await _db.Select<int>("SELECT 1;");
                var d = data.First();
                Console.WriteLine($"get from sql: {d}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            IList<Metric> metrics = new List<Metric>()
            {
                CollectUsage()
            };

            return metrics;
        }

        private Metric CollectUsage()
        {
        
            return new Metric()
            {
                //Category = Category.CPU,
                //MetricName = MetricName.USAGE,
                //MetricType = MetricType.GAUGE,
                //Value = _stats.System.CpuUtilizationPercent,
                //Unit = Unit.PERCENT,
            };
        }
    }
}
