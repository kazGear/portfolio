namespace Monitor
{
    public static class Component
    {
        public const string CPU = "cpu";
        public const string MEMORY = "memory";
        public const string DISK = "disk";
        public const string SWAP = "swap";
        public const string NETWORK = "network";
        public const string PROCESS = "process";

        public const string DOCKER = "docker";
        public const string NGINX = "nginx";
        public const string POSTGRESQL = "postgresql";

        public const string API = "api";
        public const string WORKER = "worker";
        public const string BATCH = "batch";
    }

    public static class MetricName
    {
        public const string USAGE = "usage";
        public const string AVAILABLE = "available";
        public const string RATE = "rate";
        public const string DURATION = "duration";
        public const string LATENCY = "latency";
        public const string RATIO = "ratio";
        public const string COUNT = "count";
        public const string TOTAL = "total";
        public const string RECEIVE = "receive";
        public const string SENT = "sent";
    }

    public static class EventName
    {
    }

    public static class MetricType
    {
        /// <summary>
        /// 特定の瞬間の計測値
        /// </summary>
        public const string GAUGE = "gauge";

        /// <summary>
        /// 累積値
        /// </summary>
        public const string COUNTER = "counter";
    }

    public static class Severity
    {
        public const string INFO = "info";
        public const string WARNING = "warning";
        public const string CRITICAL = "critical";
    }

    public static class Unit
    {
        public const string COUNT = "count";
        public const string PERCENT = "%";

        // Data size
        public const string BYTE = "B";
        public const string KILOBYTE = "KB";
        public const string MEGABYTE = "MB";
        public const string GIGABYTE = "GB";
        public const string TERABYTE = "TB";

        // Data rate
        public const string BYTES_PER_SECOND = "B/s";
        public const string KILOBYTES_PER_SECOND = "KB/s";
        public const string MEGABYTES_PER_SECOND = "MB/s";

        // Time
        public const string HOUR = "hour";
        public const string MINUTE = "minute";
        public const string SECOND = "second";
        public const string MILLISECOND = "millisecond";
        public const string MICROSECOND = "microsecond";
        public const string NANOSECOND = "nanosecond";

        // Frequency
        public const string HERTZ = "Hz";
        public const string KILOHERTZ = "kHz";
        public const string MEGAHERTZ = "MHz";
        public const string GIGAHERTZ = "GHz";

        // Network
        public const string PACKETS = "packets";
        public const string PACKETS_PER_SECOND = "packets/s";
        public const string REQUESTS_PER_SECOND = "requests/s";
        public const string TRANSACTIONS_PER_SECOND = "transactions/s";

        // Ratio
        public const string RATIO = "ratio";

        // Load
        public const string LOAD = "load";
    }
}
