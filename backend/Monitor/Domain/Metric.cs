using System.Text.Json;

namespace Monitor.Domain
{
    public class Metric
    {
        public string? Category { get; set; }

        public string? MetricName { get; set; }

        public string? MetricType { get; set; }

        public DateTime CollectedAt { get; set; } = DateTime.Now;

        public double? Value { get; set; }

        public string? Unit { get; set; }

        public string? InstanceId { get; set; }

        public JsonDocument? Others { get; set; } = null;

        public override string ToString()
        {
            return
                Category + "\n" +
                MetricName + "\n" +
                MetricType + "\n" +
                CollectedAt.ToString() + "\n" +
                $"value: {Value} {Unit}" + "\n" +
                InstanceId + "\n" +
                Others?.ToString() + "\n";
        }
    }
}