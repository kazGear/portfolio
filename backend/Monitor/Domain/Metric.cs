using System.Text.Json;

namespace Monitor.Domain
{
    public class Metric
    {
        public string? Component { get; set; }

        public string? MetricName { get; set; }

        public DateTime? CollectedAt { get; set; }

        public string? MetricType { get; set; }

        public double? Value { get; set; }

        public string? Unit { get; set; }

        public JsonDocument? Others { get; set; }
    }
}