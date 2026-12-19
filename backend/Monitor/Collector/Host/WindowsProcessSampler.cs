using PerformanceStatistics;

namespace Monitor.Collector.Host
{
    internal sealed class WindowsProcessSampler(IPerformanceStatistics stats)
    {
        internal IReadOnlyList<ProcessUsage> Read()
        {
            var totalBytes = stats.System.MemoryTotalMegabytes * 1024d * 1024d;
            var processes = stats.GetAllProcesses();

            return processes.Select(process => new ProcessUsage(
                process.ProcessId,
                process.ParentProcessId,
                process.ProcessName,
                process.CpuUtilizationPercent,
                totalBytes > 0 ? process.WorkingSetMemory / totalBytes * 100 : null
            )).ToList();
        }
    }
}
