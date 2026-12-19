namespace Monitor.Collector.Host
{
    internal sealed class LinuxProcessSampler(string procPath)
    {
        private sealed record Snapshot(
            int Id, int ParentId, string Name, long StartTicks, long CpuTicks, long ResidentPages);

        private Dictionary<int, Snapshot> _previous = new();
        private long? _previousCpuTicks;

        internal IReadOnlyList<ProcessUsage> Read()
        {
            try
            {
                return ReadSnapshot();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                or FormatException or OverflowException)
            {
                // ホストの情報が読めない場合、コンテナ側の値は送らない。
                return [];
            }
        }

        private IReadOnlyList<ProcessUsage> ReadSnapshot()
        {
            var totalCpuTicks = ReadTotalCpuTicks();
            var cpuDelta = totalCpuTicks - _previousCpuTicks;
            var totalMemoryBytes = ReadTotalMemoryBytes();
            var current = new Dictionary<int, Snapshot>();
            var usages = new List<ProcessUsage>();

            foreach (var directory in Directory.EnumerateDirectories(procPath))
            {
                // 数字だけなら PID のディレクトリとして処理
                if (!Path.GetFileName(directory).All(char.IsAsciiDigit)) continue;

                var process = ReadProcess(directory);
                if (process is null) continue;

                current[process.Id] = process;
                
                var cpu = GetCpuPercent(process, cpuDelta);
                var memory = process.ResidentPages * (double)Environment.SystemPageSize;
                double? memoryPercent = totalMemoryBytes > 0 ? memory / totalMemoryBytes * 100 : null;

                usages.Add(new ProcessUsage(process.Id, process.ParentId, process.Name, cpu, memoryPercent));
            }
            // 次回以降の差分比較用
            _previous = current;
            _previousCpuTicks = totalCpuTicks;

            return usages;
        }

        private double? GetCpuPercent(Snapshot current, long? totalDelta)
        {
            if (totalDelta is null or <= 0) return null;

            var previous = _previous.GetValueOrDefault(current.Id);
            if (previous is null || previous.StartTicks != current.StartTicks) return null;

            var processDelta = current.CpuTicks - previous.CpuTicks;
            if (processDelta < 0) return null;

            return Math.Min(100, processDelta * 100d / totalDelta.Value);
        }

        private long ReadTotalCpuTicks()
        {
            using var reader = File.OpenText(Path.Combine(procPath, "stat"));
            var fields = reader.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (fields is null || fields.Length < LinuxCpuStat.REQUIRED_FIELD_COUNT ||
                fields[LinuxCpuStat.LABEL_INDEX] != "cpu")
            {
                throw new FormatException("ホストの CPU 統計を読み取れません。");
            }

            // guest と guest_nice は user と nice に含まれる。
            return fields
                .Skip(LinuxCpuStat.USER_TICKS_INDEX)
                .Take(LinuxCpuStat.TOTAL_TICK_FIELD_COUNT)
                .Sum(field => long.Parse(field));
        }

        private double ReadTotalMemoryBytes()
        {
            using var reader = File.OpenText(Path.Combine(procPath, "meminfo"));
            
            var fields = reader.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (fields is null ||
                fields.Length < 3 ||
                fields[0] != "MemTotal:" ||
                fields[2] != "kB")
            {
                throw new FormatException("ホストの総メモリを読み取れません。");
            }

            return long.Parse(fields[1]) * 1024d;
        }

        private static Snapshot? ReadProcess(string directory)
        {
            try
            {
                var stat = File.ReadAllText(Path.Combine(directory, "stat"));
                var nameStart = stat.IndexOf('(');
                var nameEnd = stat.LastIndexOf(')');
                if (nameStart < 0 || nameEnd <= nameStart) return null;

                // プロセス名に空白や括弧が含まれても、末尾の括弧の後から読む。
                var fields = stat[(nameEnd + 1)..]
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (fields.Length < LinuxProcessStat.REQUIRED_FIELD_COUNT) return null;

                var parentId = int.Parse(fields[LinuxProcessStat.PARENT_PID_INDEX]);
                var userTicks = long.Parse(fields[LinuxProcessStat.USER_CPU_TICKS_INDEX]);
                var systemTicks = long.Parse(fields[LinuxProcessStat.SYSTEM_CPU_TICKS_INDEX]);
                var cpuTicks = userTicks + systemTicks;
                var startTicks = long.Parse(fields[LinuxProcessStat.START_TIME_TICKS_INDEX]);
                var pages = long.Parse(fields[LinuxProcessStat.RESIDENT_PAGE_COUNT_INDEX]);
                var name = stat[(nameStart + 1)..nameEnd];
                
                return new Snapshot(
                    int.Parse(Path.GetFileName(directory)), parentId, name, startTicks, cpuTicks, pages
                    );
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException or FormatException or OverflowException
                )
            {
                // 列挙後に終了したプロセスや、読み取れないプロセスは飛ばす。
                return null;
            }
        }
    }
}
