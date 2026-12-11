using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Process
    {
        //private readonly IProcessCounters _processCounter;

        //public Process(IProcessCounters processCounter)
        //{
        //    _processCounter = processCounter;
        //}

        //public Metric CollectCpuUsage()
        //{
        //    var processId = _processCounter.ProcessId.ToString();
        //    var parentProcessId = _processCounter.ParentProcessId.ToString();

        //    return new Metric() {
        //        Category = Category.PROCESS,
        //        MetricName = _processCounter.ProcessName,
        //        MetricType = MetricType.GAUGE,
        //        Value = _processCounter.CpuUtilizationPercent,
        //        Unit = Unit.PERCENT,
        //        InstanceId = $"{processId}(parent: {parentProcessId})",
        //    };
        //}

        //public Metric CollectMemoryUsage()
        //{
        //    var processId = _processCounter.ProcessId.ToString();
        //    var parentProcessId = _processCounter.ParentProcessId.ToString();

        //    return new Metric()
        //    {
        //        Category = Category.PROCESS,
        //        MetricName = _processCounter.ProcessName,
        //        MetricType = MetricType.GAUGE,
        //        Value = _processCounter.WorkingSetMemory / 1024 / 1024,
        //        Unit = Unit.MEGABYTE,
        //        InstanceId = $"{processId}(parent: {parentProcessId})",
        //    };
        //}
    }
}
