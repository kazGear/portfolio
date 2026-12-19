using PerformanceStatistics;
using System.ComponentModel;
using DiagnosticsProcess = System.Diagnostics.Process;

namespace Monitor.Collector.Host
{
    internal sealed class WindowsProcessSampler(IPerformanceStatistics stats)
    {
        internal IReadOnlyList<ProcessUsage> Read()
        {
            var totalBytes = stats.System.MemoryTotalMegabytes * 1024d * 1024d;
            var processes = stats.GetAllProcesses();
            var workingSets = ReadWorkingSets();

            return processes.Select(process => new ProcessUsage(
                process.ProcessId,
                process.ParentProcessId,
                process.ProcessName,
                process.CpuUtilizationPercent,
                MemoryPercent(process.ProcessId, totalBytes, workingSets)
            )).ToList();
        }

        private static Dictionary<int, long?> ReadWorkingSets()
        {
            var workingSets = new Dictionary<int, long?>();

            foreach (var process in DiagnosticsProcess.GetProcesses())
            {
                using (process)
                {
                    try
                    {
                        workingSets[process.Id] = process.WorkingSet64;
                    }
                    catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
                    {
                        // 収集中に終了したプロセスや、読み取れないプロセスは飛ばす。
                    }
                }
            }

            return workingSets;
        }

        private static double? MemoryPercent(
            int? processId, double? totalBytes, Dictionary<int, long?> workingSets)
        {
            if (processId is null || totalBytes is null or <= 0) return null;

            return workingSets.GetValueOrDefault(processId.Value) / totalBytes.Value * 100;
        }
    }
}
