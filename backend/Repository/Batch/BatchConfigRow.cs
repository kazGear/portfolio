namespace Repository.Batch
{
    public class BatchConfigRow
    {
        public long LogId { get; set; }

        public DateTime StartAt { get; set; }

        public string BatchName { get; set; } = null!;

        public TimeOnly ScheduledTime { get; set; }

        public int StartDelayMinutes { get; set; }

        public int ExpectedDurationMinutes { get; set; }

        public int TimeoutMinutes { get; set; }
    }
}
