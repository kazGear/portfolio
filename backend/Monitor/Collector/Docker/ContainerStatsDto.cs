using System.Text.Json;
using System.Text.Json.Serialization;

namespace Monitor.Collector.Docker
{
    internal class DockerContainerDto
    {
        [JsonPropertyName("Id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("Names")]
        public string[] Names { get; set; } = [];

        [JsonPropertyName("Labels")]
        public Dictionary<string, string> Labels { get; set; } = [];
    }

    internal class ContainerStatsDto
    {
        [JsonPropertyName("cpu_stats")]
        public ContainerCpuStatsDto CpuStats { get; set; } = new();

        [JsonPropertyName("precpu_stats")]
        public ContainerCpuStatsDto PreCpuStats { get; set; } = new();

        [JsonPropertyName("memory_stats")]
        public ContainerMemoryStatsDto MemoryStats { get; set; } = new();

        [JsonPropertyName("networks")]
        public Dictionary<string, ContainerNetworkStatsDto> Networks { get; set; } = [];

        [JsonPropertyName("blkio_stats")]
        public ContainerBlockIoStatsDto BlockIoStats { get; set; } = new();

        [JsonPropertyName("pids_stats")]
        public ContainerPidsStatsDto PidsStats { get; set; } = new();
    }

    internal class ContainerCpuStatsDto
    {
        [JsonPropertyName("cpu_usage")]
        public ContainerCpuUsageDto CpuUsage { get; set; } = new();

        [JsonPropertyName("system_cpu_usage")]
        public long SystemCpuUsage { get; set; }

        [JsonPropertyName("online_cpus")]
        public long? OnlineCpus { get; set; }
    }

    internal class ContainerCpuUsageDto
    {
        [JsonPropertyName("total_usage")]
        public long TotalUsage { get; set; }

        [JsonPropertyName("percpu_usage")]
        public long[] PerCpuUsage { get; set; } = [];
    }

    internal class ContainerMemoryStatsDto
    {
        [JsonPropertyName("usage")]
        public long Usage { get; set; }

        [JsonPropertyName("limit")]
        public long Limit { get; set; }

        [JsonPropertyName("stats")]
        public Dictionary<string, JsonElement> Stats { get; set; } = [];
    }

    internal class ContainerNetworkStatsDto
    {
        [JsonPropertyName("rx_bytes")]
        public long ReceiveBytes { get; set; }

        [JsonPropertyName("tx_bytes")]
        public long SentBytes { get; set; }
    }

    internal class ContainerBlockIoStatsDto
    {
        [JsonPropertyName("io_service_bytes_recursive")]
        public List<ContainerBlockIoEntryDto> ServiceBytes { get; set; } = [];
    }

    internal class ContainerBlockIoEntryDto
    {
        [JsonPropertyName("op")]
        public string Operation { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public long Value { get; set; }
    }

    internal class ContainerPidsStatsDto
    {
        [JsonPropertyName("current")]
        public long? Current { get; set; }
    }
}
