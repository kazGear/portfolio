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
                $"category: {Category}\n" +
                $"metric name: {MetricName}\n" +
                $"metric type: {MetricType}\n" +
                $"collected at: {CollectedAt.ToString()}\n" +
                $"value: {Value} {Unit}\n" +
                $"instance id: {InstanceId}\n" +
                $"others: {Others?.ToString()}\n";
        }
    }
}