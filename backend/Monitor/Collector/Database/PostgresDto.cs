namespace Monitor.Collector.Database
{
    internal class PostgresDto
    {
        public long XactCommit { get; set; }
        public long XactRollback { get; set; }
        public decimal CacheHitRate { get; set; }
        public long TempBytes { get; set; }
        public long Deadlocks { get; set; }
    }
}
