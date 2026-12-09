using System.Text.Json;

namespace Monitor.Domain
{
    public class Event
    {
        public string? Component { get; set; }

        public string? EventName { get; set; }

        public DateTime? OccurredAt { get; set; }

        /// <summary>
        /// TODO 未確定
        /// info / warning / critical
        /// 保存する必要があるか？Event_typeごとに重要度を紐づける必要がある。
        /// </summary>
        public string? severity { get; set; }

        public string? Message { get; set; }

        public JsonDocument? Others { get; set; }
    }
}