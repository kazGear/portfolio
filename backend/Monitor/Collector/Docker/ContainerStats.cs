using Monitor.Domain;
using System.Text.Json;

namespace Monitor.Collector.Docker
{
    internal class ContainerStats : IMetricCollector
    {
        private readonly string _composeServiceLabel = "com.docker.compose.service";
        private readonly DockerEngineClient _dockerClient;
        private readonly ILogger<ContainerStats> _logger;
        private readonly string[] _containerTargets;

        public ContainerStats(IConfiguration configuration, DockerEngineClient dockerClient, ILogger<ContainerStats> logger)
        {
            _dockerClient = dockerClient;
            _logger = logger;
            _containerTargets = configuration.GetSection("Monitor:Docker:Containers").Get<string[]>() ?? [];
        }

        public async Task<IList<Metric>> CollectAsync()
        {
            var metrics = new List<Metric>();

            try
            {
                var containers = await _dockerClient.GetContainersAsync();

                foreach (var target in _containerTargets)
                {
                    await CreateMetrics(target, containers, metrics);
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to get Docker container list.");
            }

            return metrics;
        }

        private async Task CreateMetrics(string target, IList<DockerContainerDto> containers, List<Metric> metrics)
        {
            var container = FindContainer(target, containers);
            if (container == null)
            {
                _logger.LogDebug("Docker container target {Target} is not running or was not found.", target);
                return;
            }

            try
            {
                var stats = await _dockerClient.GetStatsAsync(container.Id);
                metrics.AddRange(
                [
                    CpuUsage(target, stats),
                    MemoryUsage(target, stats),
                    MemoryLimit(target, stats),
                    MemoryUsageRate(target, stats),
                    NetworkReceived(target, stats),
                    NetworkSent(target, stats),
                    BlockRead(target, stats),
                    BlockWrite(target, stats),
                    PidCount(target, stats),
                ]);
            }
            catch (Exception e)
            {
                _logger.LogWarning(e, "Failed to get Docker stats for {Target}.", target);
            }
        }

        private DockerContainerDto? FindContainer(string target, IList<DockerContainerDto> containers)
        {
            var normalizedTarget = NormalizeName(target);

            foreach (var container in containers)
            {
                if (container.Labels.ContainsKey(_composeServiceLabel)
                    && NormalizeName(container.Labels[_composeServiceLabel]) == normalizedTarget)
                {
                    return container;
                }
            }

            foreach (var container in containers)
            {
                foreach (var name in container.Names)
                {
                    if (NormalizeName(name.TrimStart('/')) == normalizedTarget)
                    {
                        return container;
                    }
                }
            }

            return null;
        }

        private string NormalizeName(string name)
        {
            return new string(name.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
        }

        private long CacheBytes(Dictionary<string, JsonElement> stats)
        {
            if (stats.TryGetValue("total_inactive_file", out var totalInactiveFile)) return totalInactiveFile.GetInt64();
            if (stats.TryGetValue("inactive_file", out var inactiveFile)) return inactiveFile.GetInt64();
            if (stats.TryGetValue("cache", out var cache)) return cache.GetInt64();
            return 0;
        }

        private Metric CpuUsage(string target, ContainerStatsDto stats)
        {
            var cpuDelta = stats.CpuStats.CpuUsage.TotalUsage - stats.PreCpuStats.CpuUsage.TotalUsage;
            var systemDelta = stats.CpuStats.SystemCpuUsage - stats.PreCpuStats.SystemCpuUsage;
            var cpuCount = stats.CpuStats.OnlineCpus ?? stats.CpuStats.CpuUsage.PerCpuUsage.Length;
            var value = systemDelta <= 0 ? 0 : (double)cpuDelta / systemDelta * cpuCount * 100;

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_CPU_USAGE,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.PERCENT,
                InstanceId = target,
            };
        }

        private Metric MemoryUsage(string target, ContainerStatsDto stats)
        {
            var cacheBytes = CacheBytes(stats.MemoryStats.Stats);
            var value = Math.Max(0, stats.MemoryStats.Usage - cacheBytes);

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_MEMORY_USAGE,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.BYTE,
                InstanceId = target,
            };
        }

        private Metric MemoryLimit(string target, ContainerStatsDto stats)
        {
            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_MEMORY_LIMIT,
                MetricType = MetricType.GAUGE,
                Value = stats.MemoryStats.Limit,
                Unit = Unit.BYTE,
                InstanceId = target,
            };
        }

        private Metric MemoryUsageRate(string target, ContainerStatsDto stats)
        {
            var cacheBytes = CacheBytes(stats.MemoryStats.Stats);
            var usage = Math.Max(0, stats.MemoryStats.Usage - cacheBytes);
            var value = stats.MemoryStats.Limit <= 0 ? 0 : (double)usage / stats.MemoryStats.Limit * 100;

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_MEMORY_USAGE_RATE,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.PERCENT,
                InstanceId = target,
            };
        }

        private Metric NetworkReceived(string target, ContainerStatsDto stats)
        {
            var value = stats.Networks.Values.Sum(network => network.ReceiveBytes);

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_NETWORK_RECEIVED,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.BYTE,
                InstanceId = target,
            };
        }

        private Metric NetworkSent(string target, ContainerStatsDto stats)
        {
            var value = stats.Networks.Values.Sum(network => network.SentBytes);

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_NETWORK_SENT,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.BYTE,
                InstanceId = target,
            };
        }

        private Metric BlockRead(string target, ContainerStatsDto stats)
        {
            var value = stats.BlockIoStats.ServiceBytes
                .Where(item => item.Operation.Equals("read", StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.Value);

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_BLOCK_READ,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.BYTE,
                InstanceId = target,
            };
        }

        private Metric BlockWrite(string target, ContainerStatsDto stats)
        {
            var value = stats.BlockIoStats.ServiceBytes
                .Where(item => item.Operation.Equals("write", StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.Value);

            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_BLOCK_WRITE,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.BYTE,
                InstanceId = target,
            };
        }

        private Metric PidCount(string target, ContainerStatsDto stats)
        {
            return new Metric()
            {
                Category = Category.DOCKER,
                MetricName = MetricName.DOCKER_PID_COUNT,
                MetricType = MetricType.GAUGE,
                Value = stats.PidsStats.Current,
                Unit = Unit.COUNT,
                InstanceId = target,
            };
        }
    }
}

