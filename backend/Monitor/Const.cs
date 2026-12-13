namespace Monitor
{
    public static class Category
    {
        public const string CPU = "cpu";
        public const string MEMORY = "memory";
        public const string DISK = "disk";
        public const string SWAP = "swap";
        public const string NETWORK = "network";
        public const string PROCESS = "process";
        public const string NGINX = "nginx";
        public const string DOTNET = "dotnet";
    }

    public static class MetricName
    {
        public const string USAGE = "usage";
        public const string TOTAL_SIZE = "total_size";
        public const string RECEIVE = "receive";
        public const string SENT = "sent";
        public const string TOTAL_PAUSE_TIME = "total_pause_time";
        public const string HEAP_SIZE = "heap_size";
        public const string FRAGMENTED_SIZE = "fragmented_size";
        public const string TOTAL_COMMITED_SIZE = "total_committed_size";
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
    }
}
