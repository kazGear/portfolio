namespace Repository.Batch
{
    public class BatchConfigRow
    {
        private long _logId;
        private DateTime _startAt;
        private TimeOnly _scheduledTime;

        public long LogId
        {
            get {  return _logId; }
            set { _logId = value; }
        }

        public DateTime StartAt
        {
            get { return _startAt; }
            set { _startAt = value; }
        }

        public string BatchName { get; set; } = null!;

        public TimeOnly ScheduledTime
        {
            get { return _scheduledTime; }
            set { _scheduledTime = value; }
        }

        public int StartDelayMinutes { get; set; }

        public int ExpectedDurationMinutes { get; set; }

        public int TimeoutMinutes { get; set; }
    }
}
